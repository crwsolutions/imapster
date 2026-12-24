using Imapster.HtmlViewer.Parsing;
using SkiaSharp;
using System.Text;

namespace Imapster.HtmlViewer.Layout;

/// <summary>
/// Engine for calculating layout of parsed HTML content.
/// </summary>
public sealed class LayoutEngine
{
    /// <summary>
    /// Key identifying a unique font style for caching purposes.
    /// </summary>
    private readonly record struct FontStyleKey(string Family, SKFontStyleWeight Weight, SKFontStyleSlant Slant);

    /// <summary>
    /// Key identifying a unique line metrics query for caching purposes.
    /// </summary>
    private readonly record struct LineMetricsKey(string Family, double FontSize, bool Bold, bool Italic);

    private readonly SKTypeface _defaultTypeface;
    private readonly double _defaultFontSize;
    private readonly string _defaultFontFamily;
    private readonly Dictionary<FontStyleKey, SKTypeface> _typefaceCache = new();

    /// <summary>
    /// Maps an image source to its image bytes, or null when the image is unavailable. Set by
    /// the host (the viewer) so that images are resolved during layout, in the content width
    /// they are laid out in. Remote sources are never passed here (they are classified as
    /// unavailable first).
    /// </summary>
    public Func<string, byte[]?>? ImageProvider { get; set; }

    /// <summary>
    /// Decodes image bytes into a bitmap. Set by the host (the viewer) so that decoded
    /// bitmaps can be cached across re-layouts; null decodes with SkiaSharp directly.
    /// </summary>
    public Func<byte[], SKBitmap?>? ImageDecoder { get; set; }
    private readonly Dictionary<LineMetricsKey, (double Ascent, double Descent, double Baseline, double LineHeight)> _lineMetricsCache = new();

    // Default margins for block elements (in em units, relative to font size)
    private const double DefaultParagraphMargin = 1.0;
    private const double DefaultHeadingMarginTop = 0.67;
    private const double DefaultHeadingMarginBottom = 0.67;
    private const double DefaultBlockquoteMargin = 1.0;
    private const double DefaultListMargin = 1.0;
    private const double DefaultListItemPadding = 0.5;
    private const double DefaultMarkerWidth = 2.5; // Width for list markers in em (bullet + space)
    private const double DefaultTableCellPadding = 4; // Default padding for td/th cells (px)

    // Inline images are laid out as a single object-replacement character in the text flow, the
    // same construct browsers' layout engines use.
    private const char ObjectCharacter = '\uFFFC';

    // Explicit image dimensions above this are treated as the spacer-image hack used by many
    // marketing emails (e.g. <img width="600" height="9999"> for a one-pixel gap): the layout
    // engine clamps them back to a one-pixel line instead of laying out a giant image.
    private const double MaxImageDimension = 4096;

    // A missing image (unknown cid, remote source, undecodable bytes) is drawn as a gray
    // placeholder box with the alt text, at this size when the source carries no dimensions.
    private const double PlaceholderWidth = 160;
    private const double PlaceholderHeight = 120;

    /// <summary>
    /// Gets the font line metrics (ascent, descent, baseline, line height) for a node's font.
    /// Line height is ascent + descent + 2 and baseline is ascent + 1, so text sits near the
    /// vertical center of the line. Falls back to fontSize * 1.2 / fontSize * 0.8 when the
    /// typeface metrics are unusable (e.g. ascent <= 0). The result is cached per
    /// (family, size, bold, italic) so repeated spans share a single font query.
    /// </summary>
    private (double Ascent, double Descent, double Baseline, double LineHeight) GetLineMetrics(double fontSize, string? fontFamily, bool fontBold, bool fontItalic)
    {
        if (fontSize <= 0)
            return (0, 0, 0, 0);

        var key = new LineMetricsKey(fontFamily ?? _defaultFontFamily, fontSize, fontBold, fontItalic);
        if (_lineMetricsCache.TryGetValue(key, out var cached))
            return cached;

        var typeface = GetOrCreateTypeface(fontFamily ?? _defaultFontFamily,
            fontBold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal,
            fontItalic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright);

        using var font = new SKFont(typeface) { Size = (float)fontSize };

        var metrics = font.Metrics;
        double ascent = metrics.Ascent < 0 ? -metrics.Ascent : 0;
        double descent = metrics.Descent > 0 ? metrics.Descent : 0;

        if (ascent <= 0)
        {
            ascent = fontSize * 0.8;
            descent = fontSize * 0.2;
        }

        var lineHeight = ascent + descent + 2;
        var baseline = ascent + 1;
        var result = (ascent, descent, baseline, lineHeight);
        _lineMetricsCache[key] = result;
        return result;
    }

    /// <summary>
    /// Creates a new instance of the LayoutEngine.
    /// </summary>
    public LayoutEngine()
    {
        _defaultTypeface = SKTypeface.Default;
        _defaultFontSize = 16;
        _defaultFontFamily = "Arial";
    }

    /// <summary>
    /// Creates a new instance of the LayoutEngine with custom defaults.
    /// </summary>
    public LayoutEngine(double defaultFontSize, string defaultFontFamily)
    {
        _defaultFontSize = defaultFontSize;
        _defaultFontFamily = defaultFontFamily;
        _defaultTypeface = SKTypeface.FromFamilyName(defaultFontFamily, SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);
    }

    /// <summary>
    /// Disposes of the typeface cache.
    /// </summary>
    public void Dispose()
    {
        foreach (var typeface in _typefaceCache.Values)
        {
            typeface.Dispose();
        }
        _typefaceCache.Clear();

        // SKTypeface.Default is shared and must stay alive; the parameterized constructor
        // creates its own instance, and that one has to be released.
        if (!ReferenceEquals(_defaultTypeface, SKTypeface.Default))
            _defaultTypeface.Dispose();
    }

    /// <summary>
    /// Gets the default list style type for a list item.
    /// Returns the provided styleType if set, otherwise returns the default based on parent list type.
    /// </summary>
    private string? GetDefaultListStyleType(HtmlElementType elementType, HtmlNode? htmlNode, string? styleType)
    {
        // If a style type is explicitly set, use it
        if (!string.IsNullOrEmpty(styleType))
            return styleType;

        // For list items, check if parent is an ordered list
        if (elementType == HtmlElementType.ListItem && htmlNode?.Parent != null)
        {
            // Browsers cycle the marker style per nesting level (decimal, lower-alpha,
            // lower-roman, upper-alpha, upper-roman); an explicit type attribute on an
            // ancestor list wins at that level.
            var cycle = new[] { "decimal", "lower-alpha", "lower-roman", "upper-alpha", "upper-roman" };
            var depth = -1;
            for (var ancestor = htmlNode.Parent; ancestor is not null; ancestor = ancestor.Parent)
            {
                if (ancestor.Type != HtmlElementType.OrderedList)
                    continue;

                depth++;
                if (!string.IsNullOrEmpty(ancestor.ListType))
                    return ancestor.ListType.ToLowerInvariant();
            }

            return depth < 0 ? "disc" : cycle[depth % cycle.Length];
        }

        return styleType;
    }

    /// <summary>
    /// Layouts the given HTML node tree.
    /// </summary>
    /// <param name="htmlNode">The root HTML node.</param>
    /// <param name="availableWidth">The available width for layout.</param>
    /// <returns>The layout tree root node.</returns>
    public LayoutNode Layout(HtmlNode htmlNode, double availableWidth)
    {
        var layoutNode = ConvertHtmlNode(htmlNode, null, availableWidth);
        return layoutNode;
    }

    /// <summary>
    /// Resolves the display size of every image node in the given layout tree, using the image
    /// bytes produced by the provider. Remote sources are classified as unavailable and are
    /// never passed to the provider, so they never trigger a fetch. The tree must already be
    /// laid out at <paramref name="containerWidth"/> (see <see cref="Layout"/>), so the image
    /// width can be clamped to the content width it will be laid out in.
    /// </summary>
    /// <param name="layoutRoot">The laid-out layout tree root.</param>
    /// <param name="containerWidth">The width the content is laid out in.</param>
    /// <param name="imageProvider">Maps a source to its image bytes, or null when unavailable.</param>
    public void ResolveImages(LayoutNode layoutRoot, double containerWidth, Func<string, byte[]?>? imageProvider)
    {
        var imageNodes = new List<LayoutNode>();
        CollectImageNodes(layoutRoot, imageNodes);
        foreach (var imageNode in imageNodes)
            ResolveImageNode(imageNode, containerWidth, imageProvider);
    }

    /// <summary>
    /// Resolves a single image node's display size (see <see cref="ResolveImages"/>).
    /// </summary>
    public void ResolveImageNode(LayoutNode imageNode, double containerWidth, Func<string, byte[]?>? imageProvider)
    {
        var src = imageNode.Src ?? string.Empty;
        var explicitWidth = 0.0;
        if (TryParseLength(GetExplicitDimension(imageNode, "width"), out var parsedWidth))
            explicitWidth = parsedWidth;
        var explicitHeight = 0.0;
        if (TryParseLength(GetExplicitDimension(imageNode, "height"), out var parsedHeight))
            explicitHeight = parsedHeight;
        var (available, bitmap) = ResolveImage(src, imageProvider);

        var width = available && bitmap is not null && bitmap.Width > 0
            ? bitmap.Width
            : (explicitWidth > 0 ? explicitWidth : PlaceholderWidth);
        var height = available && bitmap is not null && bitmap.Height > 0
            ? bitmap.Height
            : (explicitHeight > 0 ? explicitHeight : PlaceholderHeight);

        // The aspect ratio comes from the decoded bitmap. An explicit width scales the height
        // proportionally; an explicit height (with no width) scales the width.
        if (available && bitmap is not null && bitmap.Width > 0 && bitmap.Height > 0)
        {
            if (explicitWidth > 0 && explicitWidth <= MaxImageDimension)
            {
                width = explicitWidth;
                height = explicitWidth * bitmap.Height / bitmap.Width;
            }
            else if (explicitHeight > 0 && explicitHeight <= MaxImageDimension)
            {
                height = explicitHeight;
                width = explicitHeight * bitmap.Width / bitmap.Height;
            }
        }

        // Explicit dimensions above the cap are the spacer-image hack; clamp them to a one-pixel
        // line so a <img width="600" height="9999"> stays a 1px gap instead of a giant box.
        width = Math.Min(Math.Max(width, 0), Math.Min(containerWidth, MaxImageDimension));
        height = explicitHeight > MaxImageDimension ? 1 : Math.Min(Math.Max(height, 0), MaxImageDimension);

        imageNode.ImageWidth = width;
        imageNode.ImageHeight = height;
        imageNode.ImageAvailable = available;
        imageNode.ImageBitmap = bitmap;
        // The node's layout size is the image size, so the inline flow can measure it directly.
        imageNode.Width = width;
        imageNode.Height = height;
    }

    private void CollectImageNodes(LayoutNode node, List<LayoutNode> imageNodes)
    {
        if (node.HtmlNode?.Type == HtmlElementType.Image)
            imageNodes.Add(node);

        foreach (var child in node.Children)
            CollectImageNodes(child, imageNodes);
    }

    private static string? GetExplicitDimension(LayoutNode node, string name)
    {
        // The HTML attribute (width="640", height="9999") wins; the CSS dimension
        // (style="width:...", style="height:...") is the fallback for images that size
        // themselves with inline CSS only.
        if (node.HtmlNode?.Attributes.TryGetValue(name, out var attribute) == true && !string.IsNullOrWhiteSpace(attribute))
            return attribute;

        var style = node.HtmlNode?.Style;
        if (style is null)
            return null;

        return name switch
        {
            "width" when style.WidthSet => style.Width.ToString(System.Globalization.CultureInfo.InvariantCulture),
            "height" when style.HeightSet => style.Height.ToString(System.Globalization.CultureInfo.InvariantCulture),
            _ => null
        };
    }

    private static bool TryParseLength(string? value, out double length)
    {
        length = 0;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var trimmed = value.Trim();

        if (trimmed.EndsWith('%', StringComparison.OrdinalIgnoreCase))
            return false;

        foreach (var unit in new[] { "rem", "em", "pt", "px", "cm", "mm", "in" })
        {
            if (trimmed.EndsWith(unit, StringComparison.OrdinalIgnoreCase))
            {
                var number = trimmed.AsSpan(0, trimmed.Length - unit.Length);
                if (double.TryParse(number, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                {
                    length = unit switch
                    {
                        "rem" => parsed * 16,
                        "em" => parsed * 16,
                        "pt" => parsed * 1.333,
                        // Absolute physical units (CSS reference pixel: 1in = 96px).
                        "cm" => parsed * 37.795275590551185,
                        "mm" => parsed * 3.7795275590551185,
                        "in" => parsed * 96,
                        _ => parsed
                    };
                    return true;
                }
                return false;
            }
        }

        return double.TryParse(trimmed, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out length);
    }

    /// <summary>
    /// Classifies an image source and returns the decoded bitmap when the image is available.
    /// <c>data:</c> URIs are self-contained and decode directly (no provider, no fetch);
    /// <c>cid:</c> and bare/relative sources are looked up through the provider; absolute URLs
    /// (<c>http(s)://</c>, <c>//host/...</c>) are never looked up and stay unavailable.
    /// </summary>
    private (bool Available, SKBitmap? Bitmap) ResolveImage(string src, Func<string, byte[]?>? imageProvider)
    {
        var trimmed = src.Trim();

        // Data URIs carry their payload inline in the HTML: decode them directly instead of
        // treating them as remote (no fetch, no provider round-trip).
        if (trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            return DecodeDataUri(trimmed);

        if (IsRemoteSource(trimmed))
            return (false, null);

        var id = trimmed;
        if (id.StartsWith("cid:", StringComparison.OrdinalIgnoreCase))
        {
            // The cid is the part after the scheme, with any <> envelope stripped and
            // lowercased, matching how the content-id is keyed by the app service.
            id = id[4..].Trim().Trim('<', '>').Trim();
            id = id.ToLowerInvariant();
        }

        if (imageProvider is null || id.Length == 0)
            return (false, null);

        var bytes = imageProvider(id);
        if (bytes is null || bytes.Length == 0)
            return (false, null);

        var bitmap = ImageDecoder is not null ? ImageDecoder(bytes) : DecodeImage(bytes);
        return (bitmap is not null, bitmap);
    }

    /// <summary>
    /// Measures a line of text in which image object characters (U+FFFC) count their image
    /// width instead of a glyph. The source map (see <see cref="BuildCharSourceMap"/>) gives
    /// the source node of every character, so the object character resolves to the image
    /// node it stands for; text runs are measured with the plain font metric. Without any
    /// object character this is exactly <see cref="MeasureText"/> on the line text.
    /// </summary>
    private double MeasureImageAware(string text, LayoutNode node, List<LayoutNode> charSources, int textStartIndex)
    {
        if (text.IndexOf(ObjectCharacter) < 0)
            return MeasureText(text, node);

        var width = 0.0;
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == ObjectCharacter)
            {
                var source = textStartIndex + i < charSources.Count ? charSources[textStartIndex + i] : null;
                width += source is not null && source.HtmlNode?.Type == HtmlElementType.Image && source.ImageWidth > 0
                    ? source.ImageWidth
                    : MeasureText(text.AsSpan(i, 1), node);
                i++;
            }
            else
            {
                var runStart = i;
                while (i < text.Length && text[i] != ObjectCharacter)
                    i++;
                width += MeasureText(text.AsSpan(runStart, i - runStart), node);
            }
        }

        return width;
    }

    private static bool IsRemoteSource(string src)
    {
        if (src.Length == 0)
            return false;

        // Protocol-relative URLs (//host/...) are remote even without a scheme prefix.
        if (src.StartsWith("//", StringComparison.Ordinal))
            return true;

        // Absolute URLs with a scheme (http://, https://, ftp://, ...). data: URIs are not
        // remote: they are self-contained and decode before this check (see ResolveImage).
        var colonIndex = src.IndexOf(':');
        return colonIndex > 0 &&
            (src.StartsWith("http", StringComparison.OrdinalIgnoreCase) ||
             src.StartsWith("ftp", StringComparison.OrdinalIgnoreCase) ||
             src.StartsWith("file", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Decodes a data URI (<c>data:[&lt;mediatype&gt;][;base64],&lt;payload&gt;</c>) into a bitmap.
    /// The payload is inline content, so it goes through the same decoder path as provider
    /// bytes (including the per-viewer bitmap cache). Returns unavailable when the URI is
    /// malformed, not base64-encoded, or the payload does not decode to a bitmap.
    /// </summary>
    private (bool Available, SKBitmap? Bitmap) DecodeDataUri(string src)
    {
        var commaIndex = src.IndexOf(',');
        if (commaIndex <= 5) // a header must follow "data:"
            return (false, null);

        var header = src.AsSpan(5, commaIndex - 5);
        if (!header.Contains("base64", StringComparison.OrdinalIgnoreCase))
            return (false, null);

        // Browsers tolerate whitespace in base64 payloads; wrapped email bodies have it.
        var source = src.AsSpan(commaIndex + 1);
        var chars = new char[source.Length];
        var count = 0;
        foreach (var c in source)
        {
            if (!char.IsWhiteSpace(c))
                chars[count++] = c;
        }
        var payload = new string(chars, 0, count);
        if (payload.Length == 0)
            return (false, null);

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(payload);
        }
        catch (FormatException)
        {
            return (false, null);
        }

        var bitmap = ImageDecoder is not null ? ImageDecoder(bytes) : DecodeImage(bytes);
        return (bitmap is not null, bitmap);
    }

    private static SKBitmap? DecodeImage(byte[] bytes)
    {
        try
        {
            return SKBitmap.Decode(bytes);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Gets whether this node has already been laid out for the given width. Layout propagates
    /// the resolved content width while converting the tree, so a node normally reaches layout
    /// exactly once; the guard keeps a containing block from laying out a subtree repeatedly,
    /// which made layout cost grow with the nesting depth of the email tables.
    /// </summary>
    private static bool IsLaidOutAt(LayoutNode node, double availableWidth) =>
        !double.IsNaN(node.LaidOutWidth) && Math.Abs(node.LaidOutWidth - availableWidth) < 0.01;

    private static void MarkLaidOut(LayoutNode node, double availableWidth) =>
        node.LaidOutWidth = availableWidth;

    /// <summary>
    /// Lays out a node (or re-lays it out when the width changed), dispatching on its layout
    /// type the way a fresh layout from <see cref="Layout"/> does.
    /// </summary>
    /// <remarks>
    /// Layout is not reentrant: a node's layout depends only on its own width, so laying
    /// out the root at a new width is enough. Every other node is reached through its
    /// parent's layout and, like a fresh layout from <see cref="Layout"/>, takes the
    /// <see cref="IsLaidOutAt"/> guard the first time its width matches and the re-layout
    /// pass the second time (a child laid out at a different width must be laid out
    /// again). Laid-out nodes are therefore always reached in a single pass.
    /// </remarks>
    private void ReLayout(LayoutNode node, double availableWidth)
    {
        switch (node.LayoutType)
        {
            case LayoutType.Block when node.HtmlNode?.Type == HtmlElementType.TableRow:
                LayoutTableRow(node, availableWidth);
                break;

            case LayoutType.Block:
                LayoutBlockNode(node, availableWidth);
                break;

            case LayoutType.Inline:
                LayoutInlineNode(node, availableWidth);
                break;

            case LayoutType.None when node.HtmlNode?.Type == HtmlElementType.Text:
                LayoutTextNode(node, availableWidth);
                break;

            case LayoutType.None when node.Children.Count > 0:
                // Unknown/deprecated elements (e.g. the legacy <font> wrapper used by many
                // emails) have no explicit layout type. Without this their content is never
                // laid out or rendered. Mirror CSS blockification: treat the element as a
                // block when it contains block-level children, otherwise as inline.
                node.LayoutType = node.Children.Any(c => c.LayoutType == LayoutType.Block)
                    ? LayoutType.Block
                    : LayoutType.Inline;

                if (node.LayoutType == LayoutType.Block)
                    LayoutBlockNode(node, availableWidth);
                else
                    LayoutInlineNode(node, availableWidth);
                break;
        }
    }

    /// <summary>
    /// Resolves the node's border-box width and the width its children lay out in. A fixed
    /// width larger than the containing block is clamped to it, so nested fixed-width tables
    /// (common in marketing emails) never overflow their parent cell.
    /// </summary>
    private static double ResolveInnerWidth(LayoutNode node, double availableWidth)
    {
        if (node.WidthSet && node.Width > availableWidth)
            node.Width = availableWidth;

        var contentWidth = node.WidthSet ? node.Width : availableWidth - node.MarginLeft - node.MarginRight;

        // Calculate content width accounting for padding and borders
        var innerWidth = contentWidth - node.PaddingLeft - node.PaddingRight - node.BorderLeftWidth - node.BorderRightWidth;

        node.Width = contentWidth;
        node.ContentWidth = innerWidth;
        return innerWidth;
    }

    /// <summary>
    /// Converts an HTML node to a layout node.
    /// </summary>
    private LayoutNode ConvertHtmlNode(HtmlNode htmlNode, HtmlStyle? parentStyle, double availableWidth)
    {
        var style = htmlNode.Style ?? new HtmlStyle();
        var mergedStyle = style.MergeWith(parentStyle);

        // Presentational alignment (the align attribute, the center element) centers the
        // element's own content, but browsers resolve it to 'start' at a table boundary: a
        // layout table nested in a centered cell must not leak the centering into its text
        // (the App Store review email centers its 600px column, not the paragraphs in it).
        if (parentStyle?.TextAlignFromAttribute == true &&
            !style.TextAlignSet &&
            !style.TextAlignFromAttribute &&
            htmlNode.Type is HtmlElementType.Table or HtmlElementType.TableHeader or HtmlElementType.TableBody
                         or HtmlElementType.TableFooter or HtmlElementType.TableRow
                         or HtmlElementType.TableCell or HtmlElementType.TableHeaderCell)
        {
            mergedStyle.TextAlign = Parsing.TextAlignment.Left;
            mergedStyle.TextAlignFromAttribute = false;
        }

        // Blockification of the marketing-email CTA pattern: an inline element that wraps a
        // block-level element (<a><table>...</table></a>) is laid out as a block, so the wrapped
        // table joins the containing flow and contributes its height. Left inline, the table is
        // laid out detached (no position, no height) and never rendered.
        var layoutType = GetLayoutType(htmlNode.Type);
        if (layoutType == LayoutType.Inline &&
            htmlNode.Children.Any(c => GetLayoutType(c.Type) == LayoutType.Block))
        {
            layoutType = LayoutType.Block;
        }

        var layoutNode = new LayoutNode
        {
            HtmlNode = htmlNode,
            LayoutType = layoutType,
            TextColor = mergedStyle.Color,
            TextTransform = mergedStyle.TextTransform,
            BackgroundColor = mergedStyle.BackgroundColor,
            FontFamily = mergedStyle.FontFamily ?? _defaultFontFamily,
            FontSize = mergedStyle.FontSize > 0 ? mergedStyle.FontSize : _defaultFontSize,
            FontBold = mergedStyle.FontWeightBold,
            FontItalic = mergedStyle.FontStyleItalic,
            TextAlign = mergedStyle.TextAlign,
            TextDecoration = mergedStyle.TextDecoration,
            TextDecorationExplicit = mergedStyle.TextDecorationSet,
            CornerRadius = mergedStyle.CornerRadius,
            VerticalAlign = mergedStyle.VerticalAlign,
            TextIndentSet = mergedStyle.TextIndentSet,
            TextIndent = mergedStyle.TextIndent,
            WhiteSpace = mergedStyle.WhiteSpace,
            LetterSpacing = mergedStyle.LetterSpacing,
            LineHeight = mergedStyle.LineHeight,
            Href = htmlNode.Href,
            Src = htmlNode.Src,
            Alt = htmlNode.Alt,
            ListItemIndex = htmlNode.ListItemIndex,
            ListStyleType = GetDefaultListStyleType(htmlNode.Type, htmlNode, mergedStyle.ListStyleType),
            ListStylePosition = mergedStyle.ListStylePosition,
            MarginLeft = mergedStyle.MarginLeftSet ? mergedStyle.MarginLeft : 0,
            MarginRight = mergedStyle.MarginRightSet ? mergedStyle.MarginRight : 0,
            MarginTop = mergedStyle.MarginTopSet ? mergedStyle.MarginTop : 0,
            MarginBottom = mergedStyle.MarginBottomSet ? mergedStyle.MarginBottom : 0,
            PaddingLeft = mergedStyle.PaddingLeftSet ? mergedStyle.PaddingLeft : 0,
            PaddingRight = mergedStyle.PaddingRightSet ? mergedStyle.PaddingRight : 0,
            PaddingTop = mergedStyle.PaddingTopSet ? mergedStyle.PaddingTop : 0,
            PaddingBottom = mergedStyle.PaddingBottomSet ? mergedStyle.PaddingBottom : 0,
            BorderLeftWidth = mergedStyle.BorderLeftWidthSet ? mergedStyle.BorderLeftWidth : 0,
            BorderRightWidth = mergedStyle.BorderRightWidthSet ? mergedStyle.BorderRightWidth : 0,
            BorderTopWidth = mergedStyle.BorderTopWidthSet ? mergedStyle.BorderTopWidth : 0,
            BorderBottomWidth = mergedStyle.BorderBottomWidthSet ? mergedStyle.BorderBottomWidth : 0,
            BorderLeftColor = mergedStyle.BorderLeftColor,
            BorderRightColor = mergedStyle.BorderRightColor,
            BorderTopColor = mergedStyle.BorderTopColor,
            BorderBottomColor = mergedStyle.BorderBottomColor,
            Width = mergedStyle.WidthSet ? mergedStyle.Width : 0,
            WidthSet = mergedStyle.WidthSet,
            MarginLeftAuto = mergedStyle.MarginLeftAuto,
            MarginRightAuto = mergedStyle.MarginRightAuto,
            Float = mergedStyle.Float
        };

        // A percentage width resolves against the available width this node is laid out in.
        if (mergedStyle.WidthPercent is { } widthPercent)
        {
            layoutNode.Width = availableWidth * (widthPercent / 100.0);
            layoutNode.WidthSet = true;
        }

        // When the CSS width is not set, fall back to the legacy HTML width attribute,
        // which is commonly used on tables in marketing emails (e.g. <table width="640">).
        // Percentage values are resolved against the available width.
        if (!layoutNode.WidthSet &&
            htmlNode.Type is HtmlElementType.Table or HtmlElementType.TableCell or HtmlElementType.TableHeaderCell &&
            htmlNode.Attributes.TryGetValue("width", out var widthAttribute) &&
            TryParseLegacyWidth(widthAttribute, availableWidth, out var attributeWidth))
        {
            layoutNode.Width = attributeWidth;
            layoutNode.WidthSet = true;
        }

        // Apply default margins for block elements if not explicitly set
        ApplyDefaultMargins(layoutNode, htmlNode.Type, mergedStyle.FontSize);

        // Images join the text flow as a single inline object (U+FFFC). Resolve their display
        // size here, in the content width they are laid out in, so the inline flow below can
        // measure them and line-break around them. Remote sources are classified as
        // unavailable and are never looked up, so they never trigger a fetch.
        if (htmlNode.Type == HtmlElementType.Image)
            ResolveImageNode(layoutNode, availableWidth, ImageProvider);

        // Convert children with the width they will actually be laid out in: their containing
        // block's content width for block elements, the inherited width for inline content.
        // Resolving it here (instead of letting the containing block relayout the subtree at
        // this width afterwards) is what keeps every node to a single layout pass.
        var childWidth = layoutNode.LayoutType == LayoutType.Block
            ? ResolveInnerWidth(layoutNode, availableWidth)
            : availableWidth;

        // Process children
        foreach (var child in htmlNode.Children)
        {
            var childLayoutNode = ConvertHtmlNode(child, mergedStyle, childWidth);
            childLayoutNode.Parent = layoutNode;
            layoutNode.Children.Add(childLayoutNode);
        }

        // A floated block shrinks to its content width (like browsers do), so an email CTA
        // table with style="float:left" renders as a compact button instead of filling the
        // container. An explicit width still wins.
        if (layoutNode.LayoutType == LayoutType.Block &&
            layoutNode.Float != Parsing.CssFloat.None &&
            !layoutNode.WidthSet)
        {
            ShrinkFloatToFit(layoutNode);
        }

        // Layout the node (see ReLayout for the width-guarded layout pass)
        ReLayout(layoutNode, availableWidth);

        return layoutNode;
    }

    /// <summary>
    /// Shrinks a floated block to its intrinsic (preferred) width: the widest block child or
    /// inline run plus the node's horizontal padding and borders. The children were already
    /// converted at the full container width; the layout pass that follows re-lays them out
    /// at the shrunken width (percentage and 100% widths resolve against it there).
    /// </summary>
    private void ShrinkFloatToFit(LayoutNode node)
    {
        var preferred = 0.0;
        foreach (var child in node.Children)
            preferred = Math.Max(preferred, MeasurePreferredWidth(child));

        var boxExtras = node.PaddingLeft + node.PaddingRight + node.BorderLeftWidth + node.BorderRightWidth;
        var shrunkWidth = Math.Min(preferred + boxExtras, node.Width);
        if (shrunkWidth >= node.Width)
            return;

        node.Width = shrunkWidth;
        node.WidthSet = true;
    }

    /// <summary>
    /// Measures a laid-out node's intrinsic width: table rows sum their cells' preferred
    /// widths (cells sit side by side), other block children contribute the widest one,
    /// and inline content is measured as one run. Used to shrink-to-fit floated blocks
    /// (see <see cref="ShrinkFloatToFit"/>).
    /// </summary>
    private double MeasurePreferredWidth(LayoutNode node)
    {
        var blockChildWidth = 0.0;
        var inlineWidth = 0.0;

        foreach (var child in node.Children)
        {
            switch (child)
            {
                case { HtmlNode: { Type: HtmlElementType.TableRow } }:
                    // Row cells sit side by side: the row is as wide as the sum of its cells.
                    inlineWidth += child.Children
                        .Where(c => c.LayoutType == LayoutType.Block)
                        .Sum(MeasurePreferredWidth);
                    break;

                case { LayoutType: LayoutType.Block }:
                    blockChildWidth = Math.Max(blockChildWidth, MeasurePreferredWidth(child));
                    break;

                case { HtmlNode: { Type: HtmlElementType.Image } }:
                    inlineWidth += child.ImageWidth;
                    break;

                case { LayoutType: LayoutType.Inline }:
                    inlineWidth += MeasureText(CollectTextFromNode(child), child);
                    break;

                case { HtmlNode: { Type: HtmlElementType.Text } }:
                    inlineWidth += MeasureText(GetDisplayText(child), node);
                    break;
            }
        }

        var contentWidth = Math.Max(blockChildWidth, inlineWidth);
        var boxExtras = node.PaddingLeft + node.PaddingRight + node.BorderLeftWidth + node.BorderRightWidth;
        return contentWidth + boxExtras;
    }

    /// <summary>
    /// Applies default margins for block elements.
    /// </summary>
    private void ApplyDefaultMargins(LayoutNode node, HtmlElementType type, double fontSize)
    {
        if (node.LayoutType != LayoutType.Block)
            return;

        // Only apply defaults if margins are not explicitly set
        switch (type)
        {
            case HtmlElementType.Paragraph:
                if (!node.HtmlNode!.Style.MarginTopSet)
                    node.MarginTop = fontSize * DefaultParagraphMargin;
                if (!node.HtmlNode!.Style.MarginBottomSet)
                    node.MarginBottom = fontSize * DefaultParagraphMargin;
                break;

            case HtmlElementType.Heading:
                if (!node.HtmlNode!.Style.MarginTopSet)
                    node.MarginTop = fontSize * DefaultHeadingMarginTop;
                if (!node.HtmlNode!.Style.MarginBottomSet)
                    node.MarginBottom = fontSize * DefaultHeadingMarginBottom;
                break;

            case HtmlElementType.Blockquote:
                if (!node.HtmlNode!.Style.MarginLeftSet)
                    node.MarginLeft = fontSize * DefaultBlockquoteMargin;
                if (!node.HtmlNode!.Style.MarginRightSet)
                    node.MarginRight = fontSize * DefaultBlockquoteMargin;
                if (!node.HtmlNode!.Style.MarginTopSet)
                    node.MarginTop = fontSize * DefaultBlockquoteMargin;
                if (!node.HtmlNode!.Style.MarginBottomSet)
                    node.MarginBottom = fontSize * DefaultBlockquoteMargin;
                break;

            case HtmlElementType.UnorderedList:
            case HtmlElementType.OrderedList:
                if (!node.HtmlNode!.Style.MarginLeftSet)
                    node.MarginLeft = fontSize * DefaultListMargin;
                if (!node.HtmlNode!.Style.MarginRightSet)
                    node.MarginRight = fontSize * DefaultListMargin;
                if (!node.HtmlNode!.Style.MarginTopSet)
                    node.MarginTop = fontSize * DefaultListMargin;
                if (!node.HtmlNode!.Style.MarginBottomSet)
                    node.MarginBottom = fontSize * DefaultListMargin;
                break;

            case HtmlElementType.ListItem:
                // Add padding for list markers
                if (!node.HtmlNode!.Style.PaddingLeftSet)
                    node.PaddingLeft = fontSize * DefaultMarkerWidth;
                if (!node.HtmlNode!.Style.PaddingTopSet)
                    node.PaddingTop = fontSize * DefaultListItemPadding;
                if (!node.HtmlNode!.Style.PaddingBottomSet)
                    node.PaddingBottom = fontSize * DefaultListItemPadding;
                break;

            case HtmlElementType.Pre:
                // Pre blocks typically have some margin
                if (!node.HtmlNode!.Style.MarginTopSet)
                    node.MarginTop = fontSize * 0.5;
                if (!node.HtmlNode!.Style.MarginBottomSet)
                    node.MarginBottom = fontSize * 0.5;
                if (!node.HtmlNode!.Style.PaddingLeftSet)
                    node.PaddingLeft = fontSize * 0.5;
                if (!node.HtmlNode!.Style.PaddingRightSet)
                    node.PaddingRight = fontSize * 0.5;
                break;
        }
    }

    /// <summary>
    /// Gets the layout type for an HTML element type.
    /// </summary>
    private LayoutType GetLayoutType(HtmlElementType elementType)
    {
        return elementType switch
        {
            HtmlElementType.Div or
            HtmlElementType.Paragraph or
            HtmlElementType.Heading or
            HtmlElementType.UnorderedList or
            HtmlElementType.OrderedList or
            HtmlElementType.ListItem or
            HtmlElementType.Blockquote or
            HtmlElementType.Pre or
            HtmlElementType.HorizontalRule or
            HtmlElementType.Section or
            HtmlElementType.Article or
            HtmlElementType.Header or
            HtmlElementType.Footer or
            HtmlElementType.Nav or
            HtmlElementType.Main or
            HtmlElementType.Center or
            HtmlElementType.Table or
            HtmlElementType.TableHeader or
            HtmlElementType.TableBody or
            HtmlElementType.TableFooter or
            HtmlElementType.TableRow or
            HtmlElementType.TableCell or
            HtmlElementType.TableHeaderCell or
            HtmlElementType.Figure or
            HtmlElementType.Address or
            HtmlElementType.DocumentFragment => LayoutType.Block,

            HtmlElementType.Span or
            HtmlElementType.Link or
            HtmlElementType.Bold or
            HtmlElementType.Italic or
            HtmlElementType.Underline or
            HtmlElementType.Code or
            HtmlElementType.Quote or
            HtmlElementType.Cite or
            HtmlElementType.Mark or
            HtmlElementType.Small or
            HtmlElementType.Subscript or
            HtmlElementType.Superscript or
            HtmlElementType.Del or
            HtmlElementType.Ins or
            HtmlElementType.Abbrev or
            HtmlElementType.Figcaption => LayoutType.Inline,

            HtmlElementType.Image => LayoutType.Inline,

            _ => LayoutType.None
        };
    }

    /// <summary>
    /// Layouts a block-level node.
    /// </summary>
    private void LayoutBlockNode(LayoutNode node, double availableWidth)
    {
        // ConvertHtmlNode already laid out this node's children at the width this block
        // resolves for them, so reaching the same width again must not repeat the work.
        if (IsLaidOutAt(node, availableWidth))
            return;

        node.LineBoxes.Clear();

        var innerWidth = ResolveInnerWidth(node, availableWidth);

        // Lay out the children in document order. Block children are laid out as they are
        // encountered; consecutive inline children are grouped into runs so that inline
        // content placed after a block (e.g. the closing text after the last paragraph of a
        // legacy <font>-wrapped email) is positioned below that block instead of at the
        // top of the container.
        // Children sit inside the node's border and padding: the renderer draws block
        // children relative to the border-box origin, so the layout bakes the top-left inset
        // into their X/Y (padding previously shrank the content width without moving it).
        var insetX = node.BorderLeftWidth + node.PaddingLeft;
        var insetY = node.BorderTopWidth + node.PaddingTop;
        var totalHeight = 0.0;
        var currentY = insetY;
        var inlineRun = new List<LayoutNode>();

        void FinishInlineRun(double y)
        {
            if (inlineRun.Count == 0)
                return;

            // Collect all inline content (text and inline elements) to create unified line breaking
            var inlineContent = CollectInlineContent(inlineRun);

            if (inlineContent.HasContent)
            {
                // Create line boxes that wrap all inline content together. Style spans (and the
                // line height/baseline) are built from the source node of each character.
                var lines = BreakTextIntoLines(inlineContent.CombinedText, node, innerWidth, inlineRun);

                // Apply the block's text alignment (td align="center", text-align: center, ...):
                // the renderer draws each line at its X, so centered content (text and images
                // alike) renders centered instead of at the line start.
                ApplyTextAlignment(lines, node, innerWidth);

                // Distribute inline elements across lines based on text positions
                LayoutInlineChildrenOnLines(inlineRun, lines, node);

                // Render the run's lines at its document position. Unlike block children
                // (drawn relative to the border-box origin), the renderer draws this node's
                // inline lines relative to the content origin, which already includes the
                // padding and border - so the inset is taken back out here.
                foreach (var line in lines)
                    line.Y += y - insetY;

                node.LineBoxes.AddRange(lines);

                var runHeight = lines.Sum(l => l.Height);
                totalHeight += runHeight;

                // Advance the running cursor past the inline run so a block child that
                // follows (e.g. a heading after a paragraph of text, the App Store review
                // email pattern) is positioned below the run instead of on top of it.
                currentY = y + runHeight;
            }

            inlineRun.Clear();
        }

        foreach (var child in node.Children)
        {
            if (child.LayoutType != LayoutType.Block)
            {
                inlineRun.Add(child);
                continue;
            }

            // A block child ends the current inline run
            FinishInlineRun(currentY);

            // Special handling for table rows - layout cells horizontally
            if (child.HtmlNode?.Type == HtmlElementType.TableRow)
            {
                LayoutTableRow(child, innerWidth);
            }
            else
            {
                LayoutBlockNode(child, innerWidth);
            }

            // Position the child element (inside the node's border and padding, offset by
            // its left margin: the content width already excludes the horizontal margins,
            // so without this offset a margined block hugs the container's left edge).
            child.X = insetX + child.MarginLeft + CalculateBlockChildXPosition(node, child, innerWidth);
            child.Y = currentY + child.MarginTop;
            currentY += child.Height + child.MarginTop + child.MarginBottom;
            totalHeight += child.Height + child.MarginTop + child.MarginBottom;
        }

        // Inline run left over at the end of the node
        FinishInlineRun(currentY);

        node.ContentHeight = totalHeight;
        // Height is the border-box: content plus the top inset (border + padding) and the
        // bottom padding and border, so that borders and the background are drawn around
        // the full box (e.g. table cells).
        node.Height = totalHeight + insetY + node.PaddingBottom + node.BorderBottomWidth;
        node.X = node.MarginLeft;
        node.Y = 0;

        MarkLaidOut(node, availableWidth);
    }

    /// <summary>
    /// Gets the display text of a text-bearing node with its text-transform applied
    /// (uppercase / lowercase / capitalize); the raw text when no transform is set.
    /// Layout measures this text and the renderer draws the line text built from it, so both
    /// stay aligned.
    /// </summary>
    private static string GetDisplayText(LayoutNode node)
    {
        var raw = node.HtmlNode?.TextContent ?? string.Empty;

        return node.TextTransform?.ToLowerInvariant() switch
        {
            "uppercase" => raw.ToUpperInvariant(),
            "lowercase" => raw.ToLowerInvariant(),
            "capitalize" => Capitalize(raw),
            _ => raw
        };
    }

    private static string Capitalize(string text)
    {
        var chars = text.ToCharArray();
        var atStart = true;
        for (var i = 0; i < chars.Length; i++)
        {
            if (char.IsWhiteSpace(chars[i]))
            {
                atStart = true;
            }
            else if (atStart)
            {
                chars[i] = char.ToUpperInvariant(chars[i]);
                atStart = false;
            }
        }
        return new string(chars);
    }

    /// <summary>
    /// Recursively collects text content from a node.
    /// </summary>
    private string CollectTextFromNode(LayoutNode node)
    {
        var textBuilder = new System.Text.StringBuilder();

        foreach (var child in node.Children)
        {
            if (child.HtmlNode?.Type == HtmlElementType.Text)
            {
                textBuilder.Append(GetDisplayText(child));
            }
            else if (child.HtmlNode?.Type == HtmlElementType.LineBreak)
            {
                // LineBreak elements insert a newline character to force line break
                textBuilder.Append('\n');
            }
            else if (child.HtmlNode?.Type == HtmlElementType.Image)
            {
                // Images join the text flow as a single object-replacement character, the same
                // construct browsers' layout engines use for inline replaced elements.
                textBuilder.Append(ObjectCharacter);
            }
            else if (child.LayoutType != LayoutType.Block)
            {
                // Block descendants (e.g. a table wrapped in a link, the CTA pattern of
                // marketing emails) are laid out as their own blocks. Letting their text
                // join the inline flow as well would draw it a second time.
                textBuilder.Append(CollectTextFromNode(child));
            }
        }

        return textBuilder.ToString();
    }

    /// <summary>
    /// Layouts a table row node with cells arranged horizontally.
    /// Cells with an explicit width (CSS width or legacy width attribute) keep that width;
    /// the remaining space is distributed evenly over the flexible cells.
    /// </summary>
    private void LayoutTableRow(LayoutNode rowNode, double availableWidth)
    {
        if (IsLaidOutAt(rowNode, availableWidth))
            return;

        var innerWidth = ResolveInnerWidth(rowNode, availableWidth);
        var cells = rowNode.Children.Where(c => c.LayoutType == LayoutType.Block).ToList();
        var cellCount = cells.Count;
        if (cellCount == 0)
        {
            rowNode.Height = 0;
            rowNode.Width = availableWidth;
            return;
        }

        // Determine each cell's explicit width (if any) and the total flexible colspan.
        var fixedTotal = 0.0;
        var flexibleColspan = 0;
        var cellWidths = new double[cellCount];

        for (var i = 0; i < cellCount; i++)
        {
            // A cell whose explicit width did not resolve to a length (e.g. an unsupported
            // unit) counts as flexible: treating a zero-width cell as fixed would starve the
            // whole row and draw every cell on top of each other at X = 0.
            if (cells[i].WidthSet && cells[i].Width > 0)
            {
                cellWidths[i] = Math.Min(cells[i].Width, availableWidth);
                fixedTotal += cellWidths[i];
            }
            else
            {
                flexibleColspan += GetColspan(cells[i]);
            }
        }

        // If the explicit widths exceed the available width, scale them down proportionally
        // so the row never overflows.
        if (fixedTotal > availableWidth && fixedTotal > 0)
        {
            var scale = availableWidth / fixedTotal;
            for (var i = 0; i < cellCount; i++)
            {
                if (cells[i].WidthSet)
                    cellWidths[i] *= scale;
            }
            fixedTotal = availableWidth;
        }

        var flexibleShare = flexibleColspan > 0
            ? Math.Max(availableWidth - fixedTotal, 0) / flexibleColspan
            : 0;

        double currentX = 0;
        double maxCellHeight = 0;

        // Layout each cell horizontally
        for (var i = 0; i < cellCount; i++)
        {
            var cell = cells[i];
            var isFixed = cell.WidthSet && cell.Width > 0;
            if (!isFixed && cell.WidthSet)
            {
                // The explicit width resolved to nothing (unsupported unit): normalize the
                // cell to flexible so ResolveInnerWidth does not keep its zero width.
                cell.WidthSet = false;
                cell.Width = 0;
            }
            var cellWidth = isFixed ? cellWidths[i] : flexibleShare * GetColspan(cell);

            // A fixed-width cell may be allocated less space than its explicit width (e.g.
            // when the row's fixed widths exceed the available width and are scaled down);
            // in that case the row allocation wins so the row never overflows.
            if (cell.WidthSet && cellWidth < cell.Width)
                cell.Width = cellWidth;

            // Layout cell with its allocated width
            LayoutBlockNode(cell, cellWidth);

            // Position cell horizontally
            cell.X = currentX;
            cell.Y = 0;

            currentX += cellWidth;
            maxCellHeight = Math.Max(maxCellHeight, cell.Height);
        }

        // Row height is the maximum cell height (including any cell margins)
        rowNode.Width = availableWidth;
        rowNode.ContentWidth = innerWidth;
        rowNode.ContentHeight = maxCellHeight;
        rowNode.Height = maxCellHeight;
        rowNode.X = rowNode.MarginLeft;
        rowNode.Y = 0;

        MarkLaidOut(rowNode, availableWidth);
    }

    /// <summary>
    /// Gets the colspan of a table cell (default 1 when not set or invalid).
    /// </summary>
    private static int GetColspan(LayoutNode cell)
    {
        if (cell.HtmlNode?.Attributes.TryGetValue("colspan", out var value) == true &&
            int.TryParse(value, out var colspan) && colspan > 0)
        {
            return colspan;
        }

        return 1;
    }

    /// <summary>
    /// Parses a legacy HTML width attribute value (e.g. width="640" or width="100%").
    /// Pixel values are clamped to the available width so fixed-width tables never
    /// overflow the viewport; percentage values are resolved against the available width.
    /// </summary>
    private static bool TryParseLegacyWidth(string value, double availableWidth, out double width)
    {
        width = 0;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        var trimmed = value.Trim();

        if (trimmed.EndsWith("%", StringComparison.OrdinalIgnoreCase))
        {
            if (!double.TryParse(trimmed.AsSpan(0, trimmed.Length - 1), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var percent))
                return false;

            width = availableWidth * (Math.Clamp(percent, 0, 100) / 100.0);
        }
        else if (!double.TryParse(trimmed, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var pixels))
        {
            return false;
        }
        else
        {
            width = Math.Min(Math.Max(pixels, 0), availableWidth);
        }

        return width > 0;
    }

    /// <summary>
    /// Layouts a text node.
    /// </summary>
    private void LayoutTextNode(LayoutNode node, double availableWidth)
    {
        var text = GetDisplayText(node);

        // Don't trim text - preserve original content for rendering
        // Treat &nbsp; (non-breaking space, U+00A0) as non-empty text
        // Check if text is empty or contains only regular whitespace (not non-breaking spaces)
        // A non-breaking space should be considered as content
        var hasNonEmptyContent = !string.IsNullOrEmpty(text) &&
            (text.Any(c => c == '\u00A0') || text.Any(c => c != ' ' && c != '\t' && c != '\r' && c != '\n'));

        node.LineBoxes.Clear();

        if (IsLaidOutAt(node, availableWidth))
            return;

        if (!hasNonEmptyContent)
        {
            node.Height = 0;
            node.Width = 0;
            MarkLaidOut(node, availableWidth);
            return;
        }

        // Break text into lines
        var lines = BreakTextIntoLines(text, node, availableWidth);
        node.LineBoxes = lines;

        // Calculate total height
        double totalHeight = 0;
        foreach (var line in lines)
        {
            totalHeight += line.Height;
        }

        node.Height = totalHeight;
        node.Width = lines.Count > 0 ? lines.Max(l => l.Width) : 0;

        MarkLaidOut(node, availableWidth);
    }

    private void LayoutInlineNode(LayoutNode node, double availableWidth)
    {
        if (IsLaidOutAt(node, availableWidth))
            return;

        // An inline child of a block parent already carries its styled line from the
        // parent's inline flow (LayoutInlineChildrenOnLines). Building own lines here
        // would shadow that copy in the renderer's FindChildLineBox and drop the
        // child's styling (link colour, bold, ...).
        if (node.Parent is { LayoutType: LayoutType.Block } && node.LineBoxes.Count > 0)
            return;

        node.LineBoxes.Clear();

        var lines = new List<LineBox>();
        var currentX = 0.0;
        var currentY = 0.0;
        var currentLineWidth = 0.0;
        var currentLineText = new System.Text.StringBuilder();
        var currentLineSpans = new List<(string text, LayoutNode sourceNode)>();
        var charIndex = 0;
        var lineStartChar = 0;
        var innerWidth = (float)(availableWidth - node.PaddingLeft - node.PaddingRight - node.BorderLeftWidth - node.BorderRightWidth);

        // Finalizes the current line (height/baseline derived from the spans on it, see AlignLineSpans)
        // and optionally advances to the next line.
        void FinishCurrentLine(bool advanceY)
        {
            if (currentLineText.Length == 0)
                return;

            var line = CreateLineBox(currentLineText.ToString(), currentLineSpans, currentLineWidth, currentY, lineStartChar, charIndex);
            lines.Add(line);
            if (advanceY)
                currentY += line.Height;

            currentLineText.Clear();
            currentLineSpans.Clear();
            currentLineWidth = 0;
            lineStartChar = charIndex;
        }

        foreach (var child in node.Children)
        {
            if (child.HtmlNode?.Type == HtmlElementType.Text)
            {
                var text = GetDisplayText(child);
                var textWidth = MeasureText(text, child);

                // Check if text fits on current line
                if (currentLineWidth + textWidth <= innerWidth && currentLineWidth > 0)
                {
                    // Fits on current line
                    currentLineText.Append(text);
                    currentLineSpans.Add((text, child));
                    currentLineWidth += textWidth;
                    child.X = currentX + (currentLineWidth - textWidth);
                    child.Y = currentY;
                    charIndex += text.Length;
                }
                else
                {
                    // Start new line if current line has content
                    FinishCurrentLine(advanceY: true);
                    currentX = 0;

                    // Check if text fits on a new line by itself
                    if (textWidth <= innerWidth)
                    {
                        currentLineText.Append(text);
                        currentLineSpans.Add((text, child));
                        currentLineWidth = textWidth;
                        child.X = 0;
                        child.Y = currentY;
                        charIndex += text.Length;
                    }
                    else
                    {
                        // Word too wide - break it
                        var (prefix, suffix) = BreakWord(text, innerWidth, node);
                        
                        if (prefix.Length > 0)
                        {
                            currentLineText.Append(prefix);
                            currentLineSpans.Add((prefix, child));
                            currentLineWidth = MeasureText(prefix, node);
                            child.X = 0;
                            child.Y = currentY;
                            charIndex += prefix.Length;
                            
                            // Add remaining suffix to the next line
                            if (suffix.Length > 0)
                            {
                                // This would require more complex handling for partial text nodes
                                // For now, we'll just add the suffix to the next line
                                FinishCurrentLine(advanceY: true);
                                currentLineText.Append(suffix);
                                currentLineSpans.Add((suffix, child));
                                currentLineWidth = MeasureText(suffix, node);
                            }
                        }
                        else
                        {
                            // Even the first character doesn't fit - force it anyway
                            FinishCurrentLine(advanceY: true);
                            currentLineText.Append(text);
                            currentLineSpans.Add((text, child));
                            currentLineWidth = textWidth;
                            child.X = 0;
                            child.Y = currentY;
                            charIndex += text.Length;
                        }
                    }
                }
            }
            else if (child.HtmlNode?.Type == HtmlElementType.LineBreak)
            {
                // <br/> forces a line break - finalize current line if there's content
                FinishCurrentLine(advanceY: false);

                // Always add an empty line for the <br/> to preserve vertical spacing
                var emptyLine = CreateLineBox(string.Empty, new List<(string text, LayoutNode sourceNode)>(), 0, currentY, charIndex, charIndex, fallbackNode: node);
                lines.Add(emptyLine);
                currentY += emptyLine.Height;

                child.X = 0;
                child.Y = currentY;
            }
            else if (child.LayoutType == LayoutType.Inline)
            {
                // Nested inline element - treat as a unit
                var childWidth = child.Width;
                
                if (currentLineWidth + childWidth <= innerWidth && currentLineWidth > 0)
                {
                    // Fits on current line
                    child.X = currentX + currentLineWidth;
                    child.Y = currentY;
                    currentLineWidth += childWidth;
                }
                else
                {
                    // Start new line
                    FinishCurrentLine(advanceY: true);
                    currentX = 0;
                    child.X = 0;
                    child.Y = currentY;
                }
            }
        }

        // Add final line if there's remaining content
        FinishCurrentLine(advanceY: true);

        // Apply text alignment
        ApplyTextAlignment(lines, node, innerWidth);

        // Calculate character positions for hit testing
        CalculateCharacterPositions(lines, node);

        // Set node dimensions
        node.LineBoxes = lines;
        node.Height = lines.Count > 0 ? lines.Sum(l => l.Height) : 0;
        node.Width = lines.Count > 0 ? lines.Max(l => l.Width) : 0;

        MarkLaidOut(node, availableWidth);
    }

    /// <summary>
    /// Creates a LineBox with style spans tracking which nodes the text comes from.
    /// The line height and per-span baseline offsets are derived from the font metrics of the
    /// spans on the line (see AlignLineSpans).
    /// </summary>
    private LineBox CreateLineBox(string text, List<(string text, LayoutNode sourceNode)> spans, double width, double y, int startCharIndex, int endCharIndex, LayoutNode? fallbackNode = null)
    {
        var line = new LineBox
        {
            Text = text,
            X = 0,
            Y = y,
            Width = width,
            StartCharIndex = startCharIndex,
            EndCharIndex = endCharIndex
        };

        // Build style spans
        var charPos = 0;
        foreach (var (spanText, sourceNode) in spans)
        {
            if (spanText.Length > 0)
            {
                line.StyleSpans.Add(new LineBox.InlineStyleSpan
                {
                    StartIndex = charPos,
                    Length = spanText.Length,
                    SourceNode = sourceNode
                });
                charPos += spanText.Length;
            }
        }

        AlignLineSpans(line, fallbackNode);
        return line;
    }

    /// <summary>
    /// Computes the line height from the tallest span and sets each span's baseline offset so
    /// that all spans on the line are baseline-aligned. For lines with a single font size this
    /// reduces to that size's own baseline.
    /// </summary>
    private void AlignLineSpans(LineBox line, LayoutNode? fallbackNode = null)
    {
        if (line.StyleSpans.Count == 0 && fallbackNode is not null)
        {
            // Empty line (e.g. from <br/>) - use the fallback node's metrics
            var fallback = GetLineMetrics(fallbackNode.FontSize, fallbackNode.FontFamily, fallbackNode.FontBold, fallbackNode.FontItalic);
            var fallbackLineHeight = ResolveLineHeight(fallbackNode);
            line.Height = Math.Max(fallbackLineHeight, fallback.LineHeight);
            line.Baseline = (line.Height - (fallback.Ascent + fallback.Descent)) / 2 + fallback.Ascent;
            return;
        }

        var spanMetrics = line.StyleSpans
            .Select(s => GetLineMetrics(s.SourceNode?.FontSize ?? 16, s.SourceNode?.FontFamily, s.SourceNode?.FontBold ?? false, s.SourceNode?.FontItalic ?? false))
            .ToList();

        if (spanMetrics.Count == 0)
            return;

        // The line must fit the largest ascent (top) and the largest descent (bottom) of all
        // spans on it. The line baseline sits at maxAscent + 1 and all spans are baseline
        // aligned on it (browser behavior for mixed font sizes). A span's own baseline is
        // ascent + 1, so its BaselineOffset is the distance from that baseline to the line
        // baseline: a smaller span (ascent < maxAscent) is drawn lower, a span defining the
        // line's tallest ascent keeps an offset of 0.
        var maxAscent = spanMetrics.Max(m => m.Ascent);
        var maxDescent = spanMetrics.Max(m => m.Descent);

        // A replaced element (image) sits on the baseline with its bottom on it and its top
        // above it (CSS vertical-align: baseline): a tall image next to "Best regards,"
        // grows the line upward to fit it. The renderer draws the image the same way
        // (bottom on the baseline), so the image height must extend the space ABOVE the
        // baseline - the space below it is the text descent only.
        // The span's source can wrap the image (a link or span around an icon), so the
        // image is resolved through the same helper the renderer uses to draw it; a
        // wrapped image still has to grow the line, otherwise it is drawn over the
        // neighbouring lines instead of taking its space in the flow.
        var maxImageHeight = line.StyleSpans
            .Select(s => Rendering.HtmlViewer.ResolveImageSource(s.SourceNode))
            .Where(img => img is not null)
            .Select(img => img!.ImageHeight)
            .DefaultIfEmpty(0)
            .Max();

        // An inline span that carries a box (background, border or vertical padding -
        // the CTA-button pattern: an <a> styled as a pill) grows the line like an image
        // does: its box top reaches padTop+borderTop above the span's ascent, its box
        // bottom padBottom+borderBottom below the descent. Without this the box is drawn
        // over the neighbouring lines instead of taking its space in the flow.
        double maxBoxAscent = 0;
        double maxBoxDescent = 0;
        for (var i = 0; i < line.StyleSpans.Count; i++)
        {
            var src = line.StyleSpans[i].SourceNode;
            if (src is null || (!HasVerticalBox(src) && src.CornerRadius <= 0))
                continue;

            maxBoxAscent = Math.Max(maxBoxAscent, spanMetrics[i].Ascent + src.PaddingTop + src.BorderTopWidth);
            maxBoxDescent = Math.Max(maxBoxDescent, spanMetrics[i].Descent + src.PaddingBottom + src.BorderBottomWidth);
        }

        var heightAboveBaseline = Math.Max(maxAscent, Math.Max(maxImageHeight, maxBoxAscent));
        var effectiveDescent = Math.Max(maxDescent, maxBoxDescent);
        var contentHeight = heightAboveBaseline + effectiveDescent;

        // A specified line-height sets the line box; the extra space is split as half-leading
        // above and below the glyphs. Without one the font metrics keep a 2px leading.
        var specifiedLineHeight = line.StyleSpans
            .Select(s => ResolveLineHeight(s.SourceNode))
            .DefaultIfEmpty(0)
            .Max();

        if (specifiedLineHeight > contentHeight)
        {
            line.Height = specifiedLineHeight;
            line.Baseline = heightAboveBaseline + (specifiedLineHeight - contentHeight) / 2;
        }
        else
        {
            line.Height = contentHeight + 2;
            line.Baseline = heightAboveBaseline + 1;
        }

        for (var i = 0; i < line.StyleSpans.Count; i++)
        {
            var (ascent, _, _, _) = spanMetrics[i];
            line.StyleSpans[i].BaselineOffset = Math.Max(0, maxAscent - ascent);
        }
    }

    /// <summary>
    /// Resolves a node's raw 'line-height' value (number, px or %) to pixels; 0 when unset
    /// or 'normal', which keeps the font-metrics line height.
    /// </summary>
    private static double ResolveLineHeight(LayoutNode? node)
    {
        var raw = node?.LineHeight;
        if (string.IsNullOrWhiteSpace(raw) || raw.Equals("normal", StringComparison.OrdinalIgnoreCase))
            return 0;

        var fontSize = node?.FontSize ?? 16;

        if (raw.EndsWith("%", StringComparison.Ordinal) &&
            double.TryParse(raw[..^1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var percent))
            return fontSize * percent / 100;

        if (raw.EndsWith("px", StringComparison.Ordinal) &&
            double.TryParse(raw[..^2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var pixels))
            return pixels;

        if (double.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var multiplier))
            return fontSize * multiplier;

        return 0;
    }

    /// <summary>
    /// Whether the node carries a box that extends its inline content vertically
    /// (vertical padding or a top/bottom border). Horizontal padding does not grow the
    /// line, so it is not part of this check.
    /// </summary>
    private static bool HasVerticalBox(LayoutNode node)
        => node.PaddingTop > 0 || node.PaddingBottom > 0 || node.BorderTopWidth > 0 || node.BorderBottomWidth > 0;

    /// <summary>
    /// Gets or creates a typeface for the given font style, caching it to avoid repeated lookups.
    /// </summary>
    private SKTypeface GetOrCreateTypeface(string family, SKFontStyleWeight weight, SKFontStyleSlant slant)
    {
        var key = new FontStyleKey(family, weight, slant);
        if (!_typefaceCache.TryGetValue(key, out var typeface))
        {
            typeface = SKTypeface.FromFamilyName(family, weight, SKFontStyleWidth.Normal, slant);
            _typefaceCache[key] = typeface;
        }
        return typeface;
    }

    /// <summary>
    /// Measures the width of text using the specified font.
    /// </summary>
    private double MeasureText(string text, LayoutNode node)
    {
        var typeface = GetOrCreateTypeface(node.FontFamily ?? _defaultFontFamily,
            node.FontBold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal,
            node.FontItalic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright);
        using var font = new SKFont(typeface) { Size = (float)node.FontSize };
        return Rendering.HtmlViewer.MeasureTextSpaced(font, text, node.LetterSpacing);
    }

    private double MeasureText(ReadOnlySpan<char> text, LayoutNode node)
    {
        var typeface = GetOrCreateTypeface(
            node.FontFamily ?? _defaultFontFamily,
            node.FontBold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal,
            node.FontItalic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright);

        using var font = new SKFont(typeface)
        {
            Size = (float)node.FontSize
        };

        return Rendering.HtmlViewer.MeasureTextSpaced(font, text, node.LetterSpacing);
    }

    /// <summary>
    /// Breaks a word into two parts that fit within the available width.
    /// </summary>
    private (string prefix, string suffix) BreakWord(
        string word,
        double availableWidth,
        LayoutNode node)
    {
        var span = word.AsSpan();

        // Check if even the first character fits.
        if (MeasureText(span[..1], node) > availableWidth)
            return (string.Empty, word);

        // Binary search for the longest prefix that fits.
        int left = 1;
        int right = span.Length;
        int bestFit = 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (MeasureText(span[..mid], node) <= availableWidth)
            {
                bestFit = mid;
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return (
            span[..bestFit].ToString(),
            span[bestFit..].ToString()
        );
    }

    /// <summary>
    /// Calculates the X position for a block child based on parent's text alignment.
    /// </summary>
    private double CalculateBlockChildXPosition(LayoutNode parent, LayoutNode child, double innerWidth)
    {
        // A right float sits at the line's end edge. Left floats start at the line start
        // (X = 0). Floats still stack vertically here: siblings do not flow beside them,
        // which keeps the single-pass layout intact.
        if (child.Float == Imapster.HtmlViewer.Parsing.CssFloat.Right && child.Width < innerWidth)
        {
            return innerWidth - child.Width;
        }

        // 'margin: <top> auto <bottom>' centres a block child narrower than its containing
        // block: the classic centered layout table of marketing emails.
        if (child.MarginLeftAuto && child.MarginRightAuto && child.Width < innerWidth)
        {
            return (innerWidth - child.Width) / 2;
        }

        // If parent has text-align: center, center the block child. Compare against the
        // content width the child was laid out in: a full-width child must not be shifted
        // by half of the parent's padding and borders.
        if (parent.TextAlign == Imapster.HtmlViewer.Parsing.TextAlignment.Center && child.Width < innerWidth)
        {
            return (innerWidth - child.Width) / 2;
        }
        
        // Block elements typically start at X=0 relative to their containing block
        // Margins are handled separately
        return 0;
    }

    /// <summary>
    /// Collects all inline content (text and inline elements) in order with their character positions.
    /// </summary>
    private InlineContent CollectInlineContent(List<LayoutNode> inlineChildren)
    {
        var content = new InlineContent();
        var textBuilder = new System.Text.StringBuilder();
        int charIndex = 0;

        foreach (var child in inlineChildren)
        {
            if (child.HtmlNode?.Type == HtmlElementType.Text)
            {
                var text = GetDisplayText(child);
                textBuilder.Append(text);
                charIndex += text.Length;
            }
            else if (child.HtmlNode?.Type == HtmlElementType.LineBreak)
            {
                // LineBreak elements insert a newline character to force line break
                textBuilder.Append('\n');
                charIndex += 1;
            }
            else if (child.HtmlNode?.Type == HtmlElementType.Image)
            {
                // Images join the text flow as a single object-replacement character.
                textBuilder.Append(ObjectCharacter);
                charIndex += 1;
            }
            else if (child.LayoutType == LayoutType.Inline)
            {
                // Collect text from inline element
                var text = CollectTextFromNode(child);
                textBuilder.Append(text);
                charIndex += text.Length;
            }
        }

        content.CombinedText = textBuilder.ToString();
        content.HasContent = textBuilder.Length > 0;
        return content;
    }

    /// <summary>
    /// Maps the characters of a single inline child (in order) to their top-level source node.
    /// Nested inline elements are attributed to the top-level inline child so that a line gets
    /// one style span per top-level styled element (matching how the inline flow is laid out).
    /// </summary>
    private void MapInlineChildSource(LayoutNode child, LayoutNode topLevelSource, List<LayoutNode> map)
    {
        if (child.HtmlNode?.Type == HtmlElementType.Image)
        {
            // The image is a single object character mapped to the image node itself, so the
            // line gets a style span that points at the image (its alt text and bitmap) even
            // when the image is wrapped in a link or span. The object character is the only
            // character of the image in the combined text, so exactly one map entry keeps
            // every map index aligned with the text position it describes.
            map.Add(child);
            return;
        }

        var source = child.LayoutType == LayoutType.Inline ? topLevelSource : child;

        if (child.HtmlNode?.Type == HtmlElementType.Text)
        {
            var text = GetDisplayText(child);
            for (var i = 0; i < text.Length; i++)
                map.Add(source);
        }
        else if (child.HtmlNode?.Type == HtmlElementType.LineBreak)
        {
            map.Add(source);
        }
        else if (child.LayoutType == LayoutType.Inline)
        {
            // A styled inline element (link, bold, ...) contributes its full text to the
            // combined text (same order as CollectInlineContent): one map entry per
            // character, all pointing at the top-level element so the line keeps one style
            // span per top-level child.
            var text = CollectTextFromNode(child);
            for (var i = 0; i < text.Length; i++)
                map.Add(topLevelSource);
        }
        else
        {
            foreach (var grandChild in child.Children)
                MapInlineChildSource(grandChild, topLevelSource, map);
        }
    }

    /// <summary>
    /// Builds a map of absolute character index -> source layout node for the combined inline
    /// text (same order as CollectInlineContent). When no inline children are provided, every
    /// character maps to the node itself.
    /// </summary>
    private List<LayoutNode> BuildCharSourceMap(string text, LayoutNode node, List<LayoutNode>? inlineChildren)
    {
        var map = new List<LayoutNode>(text.Length);

        if (inlineChildren is not null)
        {
            foreach (var child in inlineChildren)
            {
                MapInlineChildSource(child, child, map);
            }
        }
        else
        {
            for (var i = 0; i < text.Length; i++)
                map.Add(node);
        }

        return map;
    }

    /// <summary>
    /// Builds the style spans of a line (absolute character range -> relative spans pointing at
    /// the source node) and derives the line height/baseline from those spans.
    /// </summary>
    private void BuildLineStyleSpans(LineBox line, List<LayoutNode> charSources)
    {
        if (string.IsNullOrEmpty(line.Text))
            return;

        var absStart = Math.Max(0, line.StartCharIndex);
        // The absolute range may include a trailing space that is not part of the line text
        var absEnd = Math.Min(charSources.Count, absStart + line.Text.Length);

        LayoutNode? source = null;
        var spanStart = absStart;

        for (var i = absStart; i < absEnd; i++)
        {
            var current = i < charSources.Count ? charSources[i] : null;

            if (source is not null && ReferenceEquals(current, source))
                continue;

            if (source is not null)
            {
                line.StyleSpans.Add(new LineBox.InlineStyleSpan
                {
                    StartIndex = spanStart - absStart,
                    Length = i - spanStart,
                    SourceNode = source
                });
            }

            source = current;
            spanStart = i;
        }

        if (source is not null)
        {
            line.StyleSpans.Add(new LineBox.InlineStyleSpan
            {
                StartIndex = spanStart - absStart,
                Length = absEnd - spanStart,
                SourceNode = source
            });
        }

        AlignLineSpans(line);
    }

    /// <summary>
    /// Builds the style spans of a line from a per-line source-node map that is aligned
    /// with the line text (one entry per line character, null for separator spaces the
    /// line breaker inserted). The spaces are skipped (they belong to the span of the
    /// character before them), so the spans cover the whole line even when it holds
    /// several object characters with no text between them - the case where the denser
    /// combined-text map (see <see cref="BuildLineStyleSpans"/>) would fall short.
    /// </summary>
    private void BuildLineSpansFromSources(LineBox line, List<LayoutNode?> charSources)
    {
        if (string.IsNullOrEmpty(line.Text) || charSources.Count != line.Text.Length)
            return;

        LayoutNode? source = null;
        var spanStart = 0;

        for (var i = 0; i < charSources.Count; i++)
        {
            var current = charSources[i];
            if (current is null)
                continue;

            if (source is not null && ReferenceEquals(current, source))
                continue;

            if (source is not null)
            {
                line.StyleSpans.Add(new LineBox.InlineStyleSpan
                {
                    StartIndex = spanStart,
                    Length = i - spanStart,
                    SourceNode = source
                });
            }

            source = current;
            spanStart = i;
        }

        if (source is not null)
        {
            line.StyleSpans.Add(new LineBox.InlineStyleSpan
            {
                StartIndex = spanStart,
                Length = charSources.Count - spanStart,
                SourceNode = source
            });
        }

        AlignLineSpans(line);
    }

    /// <summary>
    /// Breaks text into lines based on available width.
    /// Line height/baseline are derived from font metrics of the spans on each line, so mixed
    /// font-size lines get a correct (larger) line height.
    /// The running line width is carried forward as a cumulative estimate (word and space
    /// widths) instead of re-measuring the whole line per word, and each finalized line is
    /// measured exactly once - so the cost grows linearly with the text length rather than
    /// with the square of the line length.
    /// </summary>
    private List<LineBox> BreakTextIntoLines(string text, LayoutNode node, double availableWidth, List<LayoutNode>? inlineChildren = null)
    {
        var lines = new List<LineBox>();
        var charSources = BuildCharSourceMap(text, node, inlineChildren);
        var currentY = 0.0;
        var currentLineText = new System.Text.StringBuilder();
        // Per-line source-node map, kept aligned with currentLineText (one entry per line
        // character, null for the separator spaces the line breaker inserts). The combined-
        // text charSources map is denser than the line text when a line holds several
        // object characters (image, inline element, ...) with no text between them, so it
        // cannot be used to build the line's style spans: those must line up with the
        // spaces the line text actually contains.
        var lineCharSources = new List<LayoutNode?>();
        var currentWidth = 0.0;
        var charIndex = 0;
        // Map index of the first character of the line being accumulated; the line text is
        // a window of the combined text (with the newline dropped), so the LineBox character
        // range stays aligned with charSources and with the word positions measured below.
        var lineStartChar = 0;
        // The space width is constant for the node's font, so measure it once instead of per word.
        var spaceWidth = MeasureText(" ", node);
        // Object-aware measurement is active only for lines that contain an image (U+FFFC); a
        // line without one is measured with the plain font metric (the text path is untouched).
        var lineHasObject = false;
        // Absolute character position in the combined text of the last character on the
        // current line (exclusive), used for EndCharIndex and the next lineStartChar.
        var lineEndChar = 0;
        // white-space: nowrap forbids word wraps (the space stays a space, it is just not a
        // break opportunity). Forced breaks still split lines: those come from the newline
        // segments below (<br> elements). pre semantics need no handling here - the parser
        // already keeps preformatted whitespace verbatim (NormalizeWhitespace).
        var noWrap = string.Equals(node.WhiteSpace, "nowrap", StringComparison.OrdinalIgnoreCase);

        // Emits the accumulated line, measuring its full text exactly once for the LineBox width.
        // With an image on the line the width is measured word by word (the object character
        // counts its image width, not a glyph); without one the plain metric is used, so the
        // text-only path keeps measuring the line text in a single call.
        void EmitCurrentLine()
        {
            if (currentLineText.Length == 0)
                return;

            var lineText = currentLineText.ToString();
            var line = new LineBox
            {
                Text = lineText,
                X = 0,
                Y = currentY,
                Width = lineHasObject ? MeasureImageAware(lineText, node, charSources, lineStartChar) : MeasureText(lineText, node),
                StartCharIndex = lineStartChar,
                EndCharIndex = lineEndChar
            };
            BuildLineSpansFromSources(line, lineCharSources);
            lines.Add(line);

            currentY += line.Height;
            lineStartChar = lineEndChar;
            currentLineText.Clear();
            lineCharSources.Clear();
            currentWidth = 0;
            lineHasObject = false;
        }

        // Handle newlines explicitly (from <br/> elements)
        var segments = text.Split('\n');
        var segmentIndex = 0;

        while (segmentIndex < segments.Length)
        {
            var segment = segments[segmentIndex];

            // Tokenize the segment into atomic units: words (text runs split at spaces) and
            // image object characters (U+FFFC). The segment starts at absolute position
            // charIndex in the combined text; each token's absolute position is
            // charIndex + offset-within-segment. charIndex is advanced past the entire
            // segment after all tokens are processed.
            var segmentStart = charIndex;
            var tokens = new List<(string Text, bool IsObject, int AbsPos)>();
            var pos = 0;
            while (pos < segment.Length)
            {
                while (pos < segment.Length && segment[pos] == ' ')
                    pos++;
                if (pos >= segment.Length)
                    break;

                var absPos = segmentStart + pos;
                if (segment[pos] == ObjectCharacter)
                {
                    tokens.Add((ObjectCharacter.ToString(), true, absPos));
                    pos++;
                }
                else
                {
                    var start = pos;
                    while (pos < segment.Length && segment[pos] != ' ' && segment[pos] != ObjectCharacter)
                        pos++;
                    tokens.Add((segment[start..pos], false, absPos));
                }
            }

            foreach (var (tokenText, isObject, absPos) in tokens)
            {
                var wordWidth = isObject
                    ? (absPos < charSources.Count ? charSources[absPos]?.ImageWidth ?? 0 : 0)
                    : MeasureText(tokenText, node);
                var totalWidth = currentWidth + wordWidth + (currentLineText.Length > 0 ? spaceWidth : 0);

                // With nowrap the token always joins the current line, however wide it gets.
                if (currentLineText.Length > 0 && (noWrap || totalWidth <= availableWidth))
                {
                    currentLineText.Append(" ").Append(tokenText);
                    // The inserted separator has no source node; the token characters map to
                    // the combined-text sources at the token's absolute position.
                    lineCharSources.Add(null);
                    AppendTokenSources(tokenText, absPos);
                    currentWidth = totalWidth;
                    lineHasObject |= isObject;
                }
                else
                {
                    EmitCurrentLine();
                    currentLineText.Append(tokenText);
                    AppendTokenSources(tokenText, absPos);
                    currentWidth = wordWidth;
                    lineHasObject = isObject;
                }

                // Track the end of the current line (position after this token)
                lineEndChar = absPos + tokenText.Length;
            }

            // Appends one source-node entry per character of the token (null when the
            // combined-text map has no entry there), keeping lineCharSources aligned with
            // the line text.
            void AppendTokenSources(string token, int absPos)
            {
                for (var c = 0; c < token.Length; c++)
                    lineCharSources.Add(absPos + c < charSources.Count ? charSources[absPos + c] : null);
            }

            // Advance charIndex past the entire segment
            charIndex += segment.Length;

            // Handle end of segment (either end of text or newline)
            var hadContent = currentLineText.Length > 0;
            EmitCurrentLine();
            if (!hadContent && segmentIndex < segments.Length - 1)
            {
                // Empty segment (consecutive <br/>) - add empty line to reserve vertical space
                var emptyLine = new LineBox
                {
                    Text = string.Empty,
                    X = 0,
                    Y = currentY,
                    Width = 0,
                    StartCharIndex = charIndex,
                    EndCharIndex = charIndex
                };
                AlignLineSpans(emptyLine, node);
                lines.Add(emptyLine);
                currentY += emptyLine.Height;
            }

            charIndex++; // Account for newline character
            segmentIndex++;
        }

        return lines;
    }

    /// <summary>
    /// Layouts inline children across the broken lines, distributing them based on text position.
    /// Each child's text, width and LineBox are computed once; only the per-line placement
    /// (X/Y and the line height) varies, so a child spanning N lines costs one full-text
    /// measurement instead of N.
    /// </summary>
    private void LayoutInlineChildrenOnLines(List<LayoutNode> inlineChildren, List<LineBox> lines, LayoutNode parentNode)
    {
        if (lines.Count == 0)
            return;

        // Build a map of character ranges for each child, with the child's text and width
        // precomputed once (the old code re-measured each child's full text per line it
        // spanned, which made layout quadratic for a single long text run).
        var childRanges = new List<(int start, int end, LayoutNode child, string text, double textWidth, LineBox? lineBox)>();
        int charIndex = 0;

        foreach (var child in inlineChildren)
        {
            if (child.HtmlNode?.Type == HtmlElementType.Text)
            {
                var text = GetDisplayText(child);
                // Text children are rendered through the parent's line boxes (their layout
                // type is None, so the renderer never reads their LineBoxes); only their
                // text and width are needed for placement.
                childRanges.Add((charIndex, charIndex + text.Length, child, text, MeasureText(text, parentNode), null));
                charIndex += text.Length;
            }
            else if (child.HtmlNode?.Type == HtmlElementType.LineBreak)
            {
                charIndex += 1;
            }
            else if (child.HtmlNode?.Type == HtmlElementType.Image)
            {
                // The image is a single object character occupying its (resolved) image width.
                // It has no LineBoxes: the renderer draws it directly from the node,
                // positioned on the line baseline (bottom on the baseline, top above it).
                childRanges.Add((charIndex, charIndex + 1, child, $"{ObjectCharacter}", child.ImageWidth, null));
                charIndex += 1;
            }
            else if (child.LayoutType == LayoutType.Inline)
            {
                var text = CollectTextFromNode(child);
                var textWidth = MeasureText(text, child);

                // One LineBox per child, not one per overlapping line: the renderer only
                // matches a child LineBox against a parent line when the child's full text
                // is the entire line, so copies for the other lines of a multi-line child
                // could never be found.
                var lineBox = new LineBox
                {
                    Text = text,
                    X = 0,
                    Y = 0,
                    Width = textWidth
                };

                // Style span pointing to the child (e.g. link) node
                lineBox.StyleSpans.Add(new LineBox.InlineStyleSpan
                {
                    StartIndex = 0,
                    Length = text.Length,
                    SourceNode = child
                });
                AlignLineSpans(lineBox);

                childRanges.Add((charIndex, charIndex + text.Length, child, text, textWidth, lineBox));
                charIndex += text.Length;
            }
        }

        // Layout each line and position inline children that belong on that line.
        // The line box is added to the child's LineBoxes once (not once per line it
        // overlaps), so the renderer does not walk the same line box multiple times.
        var addedLineBoxes = new HashSet<LineBox>();
        for (int lineIndex = 0; lineIndex < lines.Count; lineIndex++)
        {
            var line = lines[lineIndex];
            var lineStartY = line.Y;

            var lineStartChar = line.StartCharIndex >= 0 ? line.StartCharIndex : 0;
            var lineEndChar = line.EndCharIndex >= 0 ? line.EndCharIndex : (lineStartChar + (line.Text?.Length ?? 0));

            // Inline content starts at the line's X so it stays aligned with the line's
            // text alignment (a centered line centers its images too).
            double currentX = line.X;

            foreach (var (rangeStart, rangeEnd, child, _, textWidth, lineBox) in childRanges)
            {
                if (rangeEnd <= lineStartChar || rangeStart >= lineEndChar)
                    continue;

                child.X = currentX;
                child.Width = textWidth;

                if (child.HtmlNode?.Type == HtmlElementType.Image)
                {
                    // The image bottom sits on the line baseline and its top extends above it,
                    // so the node top is the line top plus the baseline minus the image height.
                    // No LineBoxes: the renderer draws the bitmap directly from the node.
                    child.Y = lineStartY + line.Baseline - child.ImageHeight;
                    child.Height = child.ImageHeight;
                }
                else
                {
                    child.Y = lineStartY;
                    child.Height = line.Height;

                    if (lineBox is not null && addedLineBoxes.Add(lineBox))
                    {
                        // Replace any own lines from LayoutInlineNode: the renderer matches
                        // the child line against the parent line and would otherwise render
                        // the unstyled copy instead of the styled one.
                        child.LineBoxes.Clear();
                        child.LineBoxes.Add(lineBox);
                    }
                }

                currentX += textWidth;
            }
        }
    }

    /// <summary>
    /// Helper class to hold inline content data.
    /// </summary>
    private class InlineContent
    {
        public string CombinedText { get; set; } = string.Empty;
        public bool HasContent { get; set; }
    }

    /// <summary>
    /// Applies text alignment to line boxes.
    /// </summary>
    private void ApplyTextAlignment(List<LineBox> lines, LayoutNode node, double innerWidth)
    {
        foreach (var line in lines)
        {
            switch (node.TextAlign)
            {
                case Parsing.TextAlignment.Center:
                    line.X = (innerWidth - line.Width) / 2;
                    break;
                case Parsing.TextAlignment.Right:
                    line.X = innerWidth - line.Width;
                    break;
                case Parsing.TextAlignment.Justify:
                    // Justification would require more complex logic to adjust word spacing
                    // For now, we'll just left-align
                    line.X = 0;
                    break;
                default:
                    line.X = 0;
                    break;
            }
        }
    }

    /// <summary>
    /// Calculates character positions for hit testing.
    /// </summary>
    private void CalculateCharacterPositions(List<LineBox> lines, LayoutNode node)
    {
        // This method would calculate the position of each character in the line boxes
        // for hit testing purposes. For now, we use the StartCharIndex and EndCharIndex
        // that are already set on the LineBoxes.
    }
}
