using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using System.Collections.Frozen;

namespace Imapster.HtmlViewer.Parsing;

public sealed class HtmlParser
{

    /// <summary>
    /// Elements whose text is document metadata instead of rendered content: CSS rules,
    /// scripts and head metadata. AngleSharp keeps such elements inside the table they are
    /// written in, and emails routinely place <style> blocks inside table cells, so they
    /// cannot be filtered by looking at the head only.
    /// </summary>
    private static readonly HashSet<string> NonRenderedTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "style", "script", "noscript", "template", "head", "title", "meta", "link", "base"
    };

    private readonly AngleSharp.Html.Parser.HtmlParser _angleSharpParser = new();

    /// <summary>
    /// Parses HTML into a node tree. <paramref name="viewportWidth"/> is the width the
    /// tree will be laid out at: media-scoped <c>@media</c> rules are evaluated against it.
    /// A width of 0 means "unknown", so media-scoped rules never apply (mirroring a wide
    /// desktop viewport).
    /// </summary>
    public HtmlNode Parse(string html, double viewportWidth = 0)
    {
        var document = _angleSharpParser.ParseDocument(html);
        var root = new HtmlNode { Type = HtmlElementType.DocumentFragment, TagName = "#document-fragment" };

        // Collect all <style> text (including style blocks in head and table cells) before
        // the body traversal, so display:none rules can hide elements before they are laid out.
        var rules = new List<CssRule>();
        foreach (var styleElement in document.GetElementsByTagName("style"))
            rules.AddRange(CssStyleBlock.Parse(styleElement.TextContent ?? string.Empty, viewportWidth));

        if (document.Body != null)
        {
            foreach (var child in document.Body.ChildNodes)
            {
                if (child is AngleSharp.Html.Dom.IHtmlElement e)
                {
                    ParseNode(e, root, isPreformatted: false, rules);
                }
                else if (child is AngleSharp.Dom.IText t)
                {
                    var normalizedText = NormalizeWhitespace(t.Text ?? string.Empty, isPreformatted: false);
                    if (!string.IsNullOrWhiteSpace(normalizedText))
                    {
                        root.Children.Add(HtmlNode.CreateText(normalizedText));
                    }
                }
            }
        }

        // Clean up: remove text nodes that contain only whitespace
        // This prevents extra spacing around block elements and BR tags
        CleanWhitespaceNodes(root);

        return root;
    }

    private void ParseNode(IHtmlElement element, HtmlNode parentNode, bool isPreformatted = false, IReadOnlyList<CssRule>? rules = null)
    {
        // CSS, scripts and metadata are not document content. Without this filter a <style>
        // block inside a table cell (very common in marketing emails) is laid out and drawn
        // as plain text, so its rules end up visible in the rendered email.
        if (NonRenderedTags.Contains(element.TagName))
            return;

        var node = new HtmlNode
        {
            Type = MapElementType(element.TagName),
            TagName = element.TagName
        };

        // Stylesheet rules come first (lower priority), inline styles last: inline wins.
        ApplyStyleSheetDisplay(element, rules, node.Style);
        ParseInlineStyles(element, node.Style);

        // Elements with display: none (e.g. email "preheader" hacks) are not rendered
        // by browsers, so they are skipped entirely and must not reach the layout engine.
        if (Display.IsNone(node.Style.Display))
            return;

        ParseAttributes(element, node);
        ParseDeprecatedAttributes(element, node.Style);
        ParseFontAttributes(element, node);

        // Check if this is a preformatted element
        var isCurrentPreformatted = isPreformatted || node.Type == HtmlElementType.Pre;

        switch (node.Type)
        {
            case HtmlElementType.Link:
                node.Href = element.GetAttribute("href") ?? string.Empty;
                break;

            case HtmlElementType.Image:
                node.Src = element.GetAttribute("src") ?? string.Empty;
                node.Alt = element.GetAttribute("alt") ?? string.Empty;
                break;

            case HtmlElementType.ListItem when parentNode is { Type: HtmlElementType.OrderedList or HtmlElementType.UnorderedList }:
                // Count how many ListItem siblings are already in the parent (these are the previous siblings)
                node.ListItemIndex = parentNode.Children.Count(c => c.Type == HtmlElementType.ListItem) + 1;
                break;
        }

        switch (node.Type)
        {
            case HtmlElementType.Bold: node.Style.FontWeightBold = true; break;
            case HtmlElementType.Italic: node.Style.FontStyleItalic = true; break;
            case HtmlElementType.Underline:
                node.Style.TextDecorationSet = true;
                node.Style.TextDecoration = TextDecoration.Underline;
                break;
            case HtmlElementType.Center:
                node.Style.TextAlign = TextAlignment.Center;
                break;
        }

        foreach (var child in element.ChildNodes)
        {
            if (child is AngleSharp.Html.Dom.IHtmlElement ce)
            {
                ParseNode(ce, node, isCurrentPreformatted, rules);
            }
            else if (child is AngleSharp.Dom.IText tn)
            {
                var normalizedText = NormalizeWhitespace(tn.Text ?? string.Empty, isCurrentPreformatted);
                // Treat &nbsp; (non-breaking space, U+00A0) as content, not whitespace
                // Don't filter out text that contains non-breaking spaces
                var hasContent = !string.IsNullOrEmpty(normalizedText) &&
                    (normalizedText.Contains('\u00A0') || !string.IsNullOrWhiteSpace(normalizedText));
                if (hasContent)
                {
                    node.Children.Add(HtmlNode.CreateText(normalizedText));
                }
            }
        }

        // Fallback for text that no direct child produced. Only when the element has no
        // element children: an element whose only child was skipped (display:none, like the
        // mobile-only CTA table) must not adopt the skipped subtree's text - its raw
        // TextContent would leak the hidden content as a plain text link.
        if (node.Children.Count == 0
            && !element.ChildNodes.OfType<IHtmlElement>().Any()
            && !string.IsNullOrWhiteSpace(element.TextContent))
        {
            var normalizedContent = NormalizeWhitespace(element.TextContent, isCurrentPreformatted);
            if (!string.IsNullOrEmpty(normalizedContent))
            {
                node.Children.Add(HtmlNode.CreateText(normalizedContent));
            }
        }

        node.Parent = parentNode;
        parentNode.Children.Add(node);
    }

    private void ParseAttributes(IHtmlElement element, HtmlNode node)
    {
        foreach (var attr in element.Attributes)
        {
            node.Attributes[attr.Name] = attr.Value;
        }
    }

    /// <summary>
    /// Applies the display declarations of the stylesheet rules that match the element
    /// (tag/.class/* selectors), in source order. The inline style attribute is parsed
    /// afterwards and therefore always wins.
    /// </summary>
    private static void ApplyStyleSheetDisplay(IHtmlElement element, IReadOnlyList<CssRule>? rules, HtmlStyle style)
    {
        if (rules is null || rules.Count == 0)
            return;

        foreach (var rule in rules)
        {
            var matched = false;
            foreach (var selector in rule.Selectors)
            {
                if (selector.Matches(element.TagName, element.ClassName))
                {
                    matched = true;
                    break;
                }
            }

            if (!matched)
                continue;

            foreach (var declaration in rule.Declarations)
            {
                if (declaration.Key == "display")
                    style.Display = declaration.Value;
            }
        }
    }

    private void ParseInlineStyles(IHtmlElement element, HtmlStyle style)
    {
        var styleAttr = element.GetAttribute("style");
        if (string.IsNullOrEmpty(styleAttr)) return;

        styleAttr = StripCssComments(styleAttr);

        foreach (var property in styleAttr.Split(';'))
        {
            var parts = property.Split(':', 2);
            if (parts.Length != 2) continue;

            var propertyName = parts[0].Trim().ToLowerInvariant();
            var propertyValue = StripImportant(parts[1].Trim());

            switch (propertyName)
            {
                case "font-family":
                    style.FontFamily = propertyValue.Trim('"', ' ');
                    break;

                case "font-size":
                    style.FontSize = propertyValue.ParseLength();
                    break;

                case "font-weight":
                    style.FontWeightBold = propertyValue is "bold" or "700" or "800" or "900";
                    break;

                case "font-style":
                    style.FontStyleItalic = propertyValue == "italic";
                    break;

                case "color":
                    style.Color = propertyValue.ConvertColorToHex();
                    break;

                case "background-color":
                    style.BackgroundColor = propertyValue.ConvertColorToHex();
                    break;

                case "text-decoration":
                    style.TextDecorationSet = true;
                    style.TextDecoration = propertyValue switch
                    {
                        "underline" => TextDecoration.Underline,
                        "line-through" => TextDecoration.LineThrough,
                        "blink" => TextDecoration.Blink,
                        _ => TextDecoration.None
                    };
                    break;

                case "text-align":
                    style.TextAlign = propertyValue switch
                    {
                        "right" => TextAlignment.Right,
                        "center" => TextAlignment.Center,
                        "justify" => TextAlignment.Justify,
                        _ => TextAlignment.Left
                    };
                    break;

                case "text-transform":
                    style.TextTransform = propertyValue;
                    break;

                case "text-indent":
                    style.TextIndentSet = true;
                    style.TextIndent = propertyValue.ParseLength();
                    break;

                case "letter-spacing":
                    // 'normal' and any unparseable value resolve to 0 through ParseLength.
                    style.LetterSpacingSet = true;
                    style.LetterSpacing = propertyValue.ParseLength();
                    break;

                case "margin-top":
                    style.MarginTopSet = true;
                    style.MarginTop = propertyValue.ParseLength();
                    break;

                case "margin-right":
                    style.MarginRightSet = true;
                    style.MarginRight = propertyValue.ParseLength();
                    break;

                case "margin-bottom":
                    style.MarginBottomSet = true;
                    style.MarginBottom = propertyValue.ParseLength();
                    break;

                case "margin-left":
                    style.MarginLeftSet = true;
                    style.MarginLeft = propertyValue.ParseLength();
                    break;

                case "padding":
                    ApplyBoxShorthand(style, propertyValue, isPadding: true);
                    break;

                case "margin":
                    ApplyBoxShorthand(style, propertyValue, isPadding: false);
                    break;

                case "padding-top":
                    style.PaddingTopSet = true;
                    style.PaddingTop = propertyValue.ParseLength();
                    break;

                case "padding-right":
                    style.PaddingRightSet = true;
                    style.PaddingRight = propertyValue.ParseLength();
                    break;

                case "padding-bottom":
                    style.PaddingBottomSet = true;
                    style.PaddingBottom = propertyValue.ParseLength();
                    break;

                case "padding-left":
                    style.PaddingLeftSet = true;
                    style.PaddingLeft = propertyValue.ParseLength();
                    break;

                case "width":
                    if (propertyValue != "auto" && !propertyValue.EndsWith("%", StringComparison.OrdinalIgnoreCase))
                    {
                        style.WidthSet = true;
                        style.Width = propertyValue.ParseLength();
                    }
                    break;

                case "height":
                    if (propertyValue != "auto" && !propertyValue.EndsWith("%", StringComparison.OrdinalIgnoreCase))
                    {
                        style.HeightSet = true;
                        style.Height = propertyValue.ParseLength();
                    }
                    break;

                case "border":
                    ApplyBorderShorthand(style, propertyValue, allSides: true);
                    break;

                case "border-top":
                    ApplyBorderShorthand(style, propertyValue, allSides: false, top: true);
                    break;

                case "border-right":
                    ApplyBorderShorthand(style, propertyValue, allSides: false, right: true);
                    break;

                case "border-bottom":
                    ApplyBorderShorthand(style, propertyValue, allSides: false, bottom: true);
                    break;

                case "border-left":
                    ApplyBorderShorthand(style, propertyValue, allSides: false, left: true);
                    break;

                case "border-top-width":
                    style.BorderTopWidthSet = true;
                    style.BorderTopWidth = propertyValue.ParseLength();
                    break;

                case "border-right-width":
                    style.BorderRightWidthSet = true;
                    style.BorderRightWidth = propertyValue.ParseLength();
                    break;

                case "border-bottom-width":
                    style.BorderBottomWidthSet = true;
                    style.BorderBottomWidth = propertyValue.ParseLength();
                    break;

                case "border-left-width":
                    style.BorderLeftWidthSet = true;
                    style.BorderLeftWidth = propertyValue.ParseLength();
                    break;

                case "border-top-color":
                    style.BorderTopColor = propertyValue.ConvertColorToHex();
                    break;

                case "border-right-color":
                    style.BorderRightColor = propertyValue.ConvertColorToHex();
                    break;

                case "border-bottom-color":
                    style.BorderBottomColor = propertyValue.ConvertColorToHex();
                    break;

                case "border-left-color":
                    style.BorderLeftColor = propertyValue.ConvertColorToHex();
                    break;

                case "border-radius":
                    // One to four values in top-left/top-right/bottom-right/bottom-left
                    // order; the first value is applied uniformly, which is what CTA pill
                    // buttons use ("border-radius:25px"). Percentages resolve to 0.
                    var radiusParts = propertyValue.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    style.CornerRadius = radiusParts.Length > 0 ? radiusParts[0].ParseLength() : 0;
                    break;

                case "display":
                    style.Display = propertyValue;
                    break;

                case "position":
                    style.Position = propertyValue;
                    break;

                case "float":
                    style.Float = propertyValue.ToLowerInvariant() switch
                    {
                        "left" => CssFloat.Left,
                        "right" => CssFloat.Right,
                        _ => CssFloat.None
                    };
                    break;

                case "list-style-type":
                    style.ListStyleType = propertyValue;
                    break;

                case "list-style-position":
                    style.ListStylePositionSet = true;
                    style.ListStylePosition = propertyValue;
                    break;

                case "vertical-align":
                    style.VerticalAlign = propertyValue switch
                    {
                        "sub" => VerticalAlign.Sub,
                        "super" => VerticalAlign.Super,
                        "top" => VerticalAlign.Top,
                        "text-top" => VerticalAlign.TextTop,
                        "middle" => VerticalAlign.Middle,
                        "bottom" => VerticalAlign.Bottom,
                        "text-bottom" => VerticalAlign.TextBottom,
                        _ => VerticalAlign.Baseline
                    };
                    break;

                case "white-space":
                    style.WhiteSpace = propertyValue;
                    break;
            }
        }
    }

    /// <summary>
    /// Applies the CSS <c>padding</c>/<c>margin</c> shorthand (one to four values in
    /// top/right/bottom/left order) to the style. Longhand properties written after the
    /// shorthand in the same style attribute win, as they are parsed in order.
    /// </summary>
    private static void ApplyBoxShorthand(HtmlStyle style, string value, bool isPadding)
    {
        var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
            return;

        var top = parts[0];
        var right = parts.Length >= 2 ? parts[1] : top;
        var bottom = parts.Length >= 3 ? parts[2] : top;
        var left = parts.Length >= 4 ? parts[3] : right;

        if (isPadding)
        {
            style.PaddingTopSet = true; style.PaddingTop = top.ParseLength();
            style.PaddingRightSet = true; style.PaddingRight = right.ParseLength();
            style.PaddingBottomSet = true; style.PaddingBottom = bottom.ParseLength();
            style.PaddingLeftSet = true; style.PaddingLeft = left.ParseLength();
        }
        else
        {
            style.MarginTopSet = true; style.MarginTop = top.ParseLength();
            style.MarginRightSet = true; style.MarginRight = right.ParseLength();
            style.MarginBottomSet = true; style.MarginBottom = bottom.ParseLength();
            style.MarginLeftSet = true; style.MarginLeft = left.ParseLength();
        }
    }

    /// <summary>
    /// Applies the CSS border shorthand (<c>border: 1px solid #ccc</c>, <c>border-top: ...</c>)
    /// in free token order: a token starting with a digit sets the width, a color token sets
    /// the color, border-style keywords (solid, dashed, ...) are accepted, and 'none' zeroes
    /// the width. Marketing emails draw their section rules with
    /// <c>border-top/bottom: 1px solid #C6C6C6</c>, which the longhands alone never see.
    /// </summary>
    private static void ApplyBorderShorthand(HtmlStyle style, string value, bool allSides, bool top = false, bool right = false, bool bottom = false, bool left = false)
    {
        var tokens = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0)
            return;

        var width = 0.0;
        string? color = null;
        var sawWidth = false;

        foreach (var token in tokens)
        {
            if (token.Equals("none", StringComparison.OrdinalIgnoreCase) ||
                token.Equals("hidden", StringComparison.OrdinalIgnoreCase))
            {
                sawWidth = true;
                width = 0;
            }
            else if (token is "solid" or "dashed" or "dotted" or "double" or "groove" or "ridge" or "inset" or "outset")
            {
                // Border-style keyword: the border is visible; the width comes from a width
                // token (emails always spell one out).
            }
            else if (token.Length > 0 && (char.IsDigit(token[0]) || token[0] == '.'))
            {
                sawWidth = true;
                width = token.ParseLength();
            }
            else
            {
                color = token.ConvertColorToHex() ?? color;
            }
        }

        if (!sawWidth)
            return;

        void SetAll()
        {
            style.BorderTopWidthSet = true; style.BorderTopWidth = width;
            style.BorderRightWidthSet = true; style.BorderRightWidth = width;
            style.BorderBottomWidthSet = true; style.BorderBottomWidth = width;
            style.BorderLeftWidthSet = true; style.BorderLeftWidth = width;
            if (color is not null)
            {
                style.BorderTopColor = color; style.BorderRightColor = color;
                style.BorderBottomColor = color; style.BorderLeftColor = color;
            }
        }

        if (allSides)
        {
            SetAll();
            return;
        }

        if (top)
        {
            style.BorderTopWidthSet = true; style.BorderTopWidth = width;
            if (color is not null) style.BorderTopColor = color;
        }
        if (right)
        {
            style.BorderRightWidthSet = true; style.BorderRightWidth = width;
            if (color is not null) style.BorderRightColor = color;
        }
        if (bottom)
        {
            style.BorderBottomWidthSet = true; style.BorderBottomWidth = width;
            if (color is not null) style.BorderBottomColor = color;
        }
        if (left)
        {
            style.BorderLeftWidthSet = true; style.BorderLeftWidth = width;
            if (color is not null) style.BorderLeftColor = color;
        }
    }

    /// <summary>
    /// Removes the trailing '!important' modifier from a CSS property value.
    /// Email HTML frequently uses inline styles such as <c>width: 480px !important</c>;
    /// the length/color parsers only understand the plain value, so the modifier has to
    /// be stripped first or the property is silently dropped (width 0, null color, ...).
    /// </summary>
    private static string StripImportant(string value)
    {
        var index = value.IndexOf("!", StringComparison.Ordinal);
        if (index < 0)
            return value;

        var stripped = value[..index].TrimEnd();
        return string.IsNullOrEmpty(stripped) ? value : stripped;
    }

    /// <summary>
    /// Removes CSS comments (<c>/* ... */</c>) from an inline style attribute.
    /// Runs as a single character scan instead of a regex; the benchmark measured it
    /// at ~6x cheaper than the <c>GeneratedRegex</c> that previously ran on every
    /// element with a style attribute.
    /// </summary>
    private static string StripCssComments(string styleAttr)
    {
        var start = styleAttr.IndexOf("/*", StringComparison.Ordinal);
        if (start < 0)
            return styleAttr;

        var sb = new System.Text.StringBuilder(styleAttr.Length);
        var pos = 0;

        while (start >= 0)
        {
            sb.Append(styleAttr, pos, start - pos);
            var end = styleAttr.IndexOf("*/", start + 2, StringComparison.Ordinal);
            if (end < 0)
            {
                pos = start;
                break;
            }
            pos = end + 2;
            start = styleAttr.IndexOf("/*", pos, StringComparison.Ordinal);
        }

        sb.Append(styleAttr, pos, styleAttr.Length - pos);
        return sb.ToString();
    }

    /// <summary>
    /// Parses deprecated HTML attributes (like 'align') and converts them to CSS styles.
    /// This handles legacy HTML that uses deprecated attributes for styling.
    /// Only applies the deprecated attribute if the style hasn't been explicitly set.
    /// </summary>
    private static readonly FrozenDictionary<string, TextAlignment> AlignValues =
        new Dictionary<string, TextAlignment>(StringComparer.OrdinalIgnoreCase)
        {
            ["left"] = TextAlignment.Left,
            ["center"] = TextAlignment.Center,
            ["right"] = TextAlignment.Right,
            ["justify"] = TextAlignment.Justify
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    private void ParseDeprecatedAttributes(IHtmlElement element, HtmlStyle style)
    {
        // Handle the deprecated 'bgcolor' attribute (table/tr/td): the background colour of
        // marketing-email CTA buttons (<table bgcolor="#111111">). Only applies while no
        // background-color was set via the style attribute.
        var bgcolorAttr = element.GetAttribute("bgcolor");
        if (!string.IsNullOrWhiteSpace(bgcolorAttr) && style.BackgroundColor is null)
            style.BackgroundColor = bgcolorAttr.ConvertColorToHex();

        // Handle deprecated 'align' attribute on td, th, div, p, etc.
        // Only apply if text-align hasn't been explicitly set via style attribute
        var alignAttr = element.GetAttribute("align");
        if (string.IsNullOrEmpty(alignAttr))
            return;

        if (!AlignValues.TryGetValue(alignAttr, out var alignment))
            return;

        // Unknown values are ignored, and align only applies while text-align is still
        // at its default, so an explicit style attribute value is never overridden.
        if (style.TextAlign == TextAlignment.Left)
        {
            style.TextAlign = alignment;
        }
    }

    /// <summary>
    /// Parses deprecated &lt;font&gt; element attributes (face, size, color) into CSS styles.
    /// Many emails wrap their body in &lt;font face="..." size="2" color="#000000"&gt;;
    /// without this the element's styling is lost and, depending on the layout, its content
    /// is dropped entirely. Only applied when the property was not explicitly set via a
    /// style attribute.
    /// </summary>
    private static void ParseFontAttributes(IHtmlElement element, HtmlNode node)
    {
        if (!element.TagName.Equals("font", StringComparison.OrdinalIgnoreCase))
            return;

        var style = node.Style;

        var face = element.GetAttribute("face");
        if (!string.IsNullOrWhiteSpace(face) && style.FontFamily is null)
            style.FontFamily = face.Trim().Trim('"', '\'');

        var color = element.GetAttribute("color");
        if (!string.IsNullOrWhiteSpace(color) && style.Color is null)
            style.Color = color.ConvertColorToHex();

        var size = element.GetAttribute("size");
        if (TryParseFontSize(size, out var fontSize))
            style.FontSize = fontSize;
    }

    /// <summary>
    /// Maps the legacy &lt;font size&gt; attribute (1-7) to a pixel font size, using the
    /// browser default sizes (1-2 = ~10px, 3 = ~12px, 4 = ~14px, 5 = ~18px, 6 = ~24px,
    /// 7 = ~36px). Values outside 1-7 are ignored.
    /// </summary>
    private static bool TryParseFontSize(string? size, out double fontSize)
    {
        fontSize = 0;

        if (string.IsNullOrWhiteSpace(size) || !int.TryParse(size, out var value))
            return false;

        if (value is < 1 or > 7)
            return false;

        fontSize = value switch
        {
            1 => 10,
            2 => 10,
            3 => 12,
            4 => 14,
            5 => 18,
            6 => 24,
            7 => 36,
            _ => 14
        };

        return true;
    }

    private static readonly FrozenDictionary<string, HtmlElementType> ElementTypes =
        new Dictionary<string, HtmlElementType>(StringComparer.OrdinalIgnoreCase)
        {
            ["p"] = HtmlElementType.Paragraph,
            ["h1"] = HtmlElementType.Heading,
            ["h2"] = HtmlElementType.Heading,
            ["h3"] = HtmlElementType.Heading,
            ["h4"] = HtmlElementType.Heading,
            ["h5"] = HtmlElementType.Heading,
            ["h6"] = HtmlElementType.Heading,
            ["ul"] = HtmlElementType.UnorderedList,
            ["ol"] = HtmlElementType.OrderedList,
            ["li"] = HtmlElementType.ListItem,
            ["span"] = HtmlElementType.Span,
            ["a"] = HtmlElementType.Link,
            ["img"] = HtmlElementType.Image,
            ["strong"] = HtmlElementType.Bold,
            ["b"] = HtmlElementType.Bold,
            ["em"] = HtmlElementType.Italic,
            ["i"] = HtmlElementType.Italic,
            ["u"] = HtmlElementType.Underline,
            ["div"] = HtmlElementType.Div,
            ["pre"] = HtmlElementType.Pre,
            ["blockquote"] = HtmlElementType.Blockquote,
            ["br"] = HtmlElementType.LineBreak,
            ["hr"] = HtmlElementType.HorizontalRule,
            ["button"] = HtmlElementType.Button,
            ["input"] = HtmlElementType.Input,
            ["table"] = HtmlElementType.Table,
            ["thead"] = HtmlElementType.TableHeader,
            ["tbody"] = HtmlElementType.TableBody,
            ["tfoot"] = HtmlElementType.TableFooter,
            ["tr"] = HtmlElementType.TableRow,
            ["td"] = HtmlElementType.TableCell,
            ["th"] = HtmlElementType.TableHeaderCell,
            ["section"] = HtmlElementType.Section,
            ["article"] = HtmlElementType.Article,
            ["header"] = HtmlElementType.Header,
            ["footer"] = HtmlElementType.Footer,
            ["nav"] = HtmlElementType.Nav,
            ["main"] = HtmlElementType.Main,
            ["center"] = HtmlElementType.Center,
            ["code"] = HtmlElementType.Code,
            ["q"] = HtmlElementType.Quote,
            ["cite"] = HtmlElementType.Cite,
            ["mark"] = HtmlElementType.Mark,
            ["small"] = HtmlElementType.Small,
            ["sub"] = HtmlElementType.Subscript,
            ["sup"] = HtmlElementType.Superscript,
            ["del"] = HtmlElementType.Del,
            ["ins"] = HtmlElementType.Ins,
            ["abbr"] = HtmlElementType.Abbrev,
            ["address"] = HtmlElementType.Address,
            ["figure"] = HtmlElementType.Figure,
            ["figcaption"] = HtmlElementType.Figcaption,
            ["body"] = HtmlElementType.Div
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    private static HtmlElementType MapElementType(string tagName)
        => ElementTypes.TryGetValue(tagName, out var type) ? type : HtmlElementType.Unknown;

    /// <summary>
    /// Removes text nodes that contain only whitespace (spaces).
    /// These typically come from formatting/indentation in the source HTML and don't contribute to content.
    /// Preserves non-breaking spaces (&nbsp;) as they are intentional content.
    /// </summary>
    private void CleanWhitespaceNodes(HtmlNode node)
    {
        for (int i = node.Children.Count - 1; i >= 0; i--)
        {
            var child = node.Children[i];

            // Remove text nodes that are only whitespace (but NOT non-breaking spaces)
            // Non-breaking spaces (U+00A0) are intentional content
            if (child.Type == HtmlElementType.Text && 
                !string.IsNullOrEmpty(child.TextContent) &&
                !child.TextContent.Contains('\u00A0') &&
                string.IsNullOrWhiteSpace(child.TextContent))
            {
                node.Children.RemoveAt(i);
            }
            else
            {
                // Recursively clean children
                CleanWhitespaceNodes(child);
            }
        }
    }

    /// <summary>
    /// Trims collapsible whitespace from text nodes according to HTML whitespace rules.
    /// Removes leading/trailing spaces from text nodes that come after/before block-level elements or BR tags.
    /// Only trims actual space characters (U+0020), not all whitespace, to preserve formatting intent.
    /// This ensures that formatted (indented/newline-separated) HTML renders the same as single-line HTML.
    /// </summary>
    private void TrimCollapsibleWhitespace(HtmlNode node)
    {
        // Process all children recursively
        for (int i = 0; i < node.Children.Count; i++)
        {
            var child = node.Children[i];

            // Check if this is a text node
            if (child.Type == HtmlElementType.Text && !string.IsNullOrEmpty(child.TextContent))
            {
                var originalContent = child.TextContent;

                // Check if we should trim leading whitespace
                // Trim only if this is the first child or the previous sibling is a block element or BR
                // AND the text starts with space characters
                if ((i == 0 || IsBlockElement(node.Children[i - 1]) || node.Children[i - 1].Type == HtmlElementType.LineBreak) &&
                    child.TextContent.StartsWith(" "))
                {
                    child.TextContent = child.TextContent.TrimStart(' ');
                }

                // Check if we should trim trailing whitespace
                // Trim only if this is the last child or the next sibling is a block element or BR
                // AND the text ends with space characters
                if ((i == node.Children.Count - 1 || IsBlockElement(node.Children[i + 1]) || node.Children[i + 1].Type == HtmlElementType.LineBreak) &&
                    child.TextContent.EndsWith(" "))
                {
                    child.TextContent = child.TextContent.TrimEnd(' ');
                }

                // Remove text nodes that became empty after trimming (but log if content changed unexpectedly)
                if (string.IsNullOrEmpty(child.TextContent) && !string.IsNullOrEmpty(originalContent))
                {
                    node.Children.RemoveAt(i);
                    i--;
                }
            }
            else
            {
                // Recursively process non-text children
                TrimCollapsibleWhitespace(child);
            }
        }
    }

    /// <summary>
    /// Determines if an HTML element is a block-level element.
    /// Block-level elements create new formatting contexts and boundaries where whitespace collapses.
    /// Note: LineBreak (BR) is not included as a block element for whitespace trimming purposes,
    /// since it's technically an inline element that should preserve surrounding whitespace handling.
    /// </summary>
    private bool IsBlockElement(HtmlNode node)
    {
        return node.Type switch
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
            HtmlElementType.DocumentFragment => true,
            _ => false
        };
    }

    /// <summary>
    /// Normalizes whitespace in HTML text nodes according to HTML standards.
    /// Collapses multiple spaces/newlines into single spaces but preserves intentional spaces.
    /// For preformatted text, preserves all whitespace including newlines.
    /// Handles leading/trailing whitespace at block boundaries appropriately.
    /// Runs as a single character scan instead of a regex with a placeholder round-trip;
    /// the benchmark measured it at ~9x cheaper. When the text contains no collapsible
    /// whitespace the input string is returned unchanged, so most short text nodes
    /// allocate nothing.
    /// </summary>
    private string NormalizeWhitespace(string text, bool isPreformatted = false)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        // For preformatted text, don't normalize - preserve all whitespace
        if (isPreformatted)
            return text;

        // Preserve non-breaking spaces (U+00A0): they are content, not collapsible
        // whitespace, and are emitted verbatim while surrounding whitespace runs
        // are collapsed to a single space.
        var builder = new System.Text.StringBuilder(text.Length);
        var modified = false;
        bool inSpaceRun = false;
        bool firstNonSpace = true;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];

            if (c == '\u00A0')
            {
                inSpaceRun = false;
                firstNonSpace = false;
                builder.Append(c);
            }
            else if (char.IsWhiteSpace(c))
            {
                if (inSpaceRun)
                {
                    // Extra whitespace in a run: only a modification when the run
                    // was already emitted as a space.
                    modified |= builder.Length > 0 && builder[^1] == ' ';
                }
                else
                {
                    builder.Append(' ');
                    inSpaceRun = true;
                    if (!firstNonSpace)
                        modified = true;
                }
            }
            else
            {
                inSpaceRun = false;
                firstNonSpace = false;
                builder.Append(c);
            }
        }

        return modified ? builder.ToString() : text;
    }
}
