using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using System.Diagnostics;

namespace Imapster.HtmlViewer.Rendering;

public partial class HtmlViewer : SKCanvasView
{
    /// <summary>
    /// Optional diagnostic sink for phase timing lines (parse/layout/paint). The host app can
    /// route these into a log file; the lines are always mirrored to the debug output as well.
    /// </summary>
    public static Action<string>? Trace { get; set; }

    private static void TraceLine(string message)
    {
        // The host sink (LoadTrace.Log) already mirrors to the debug output; writing
        // directly as well made every line appear twice in the VS output window.
        if (Trace is null)
            Debug.WriteLine($"[LoadTrace] {message}");
        else
            Trace(message);
    }

    private readonly LayoutEngine _layoutEngine;
    private readonly RenderContext _renderContext;
    private readonly HtmlParser _htmlParser;
    private LayoutNode? _layoutRoot;
    private HtmlNode? _htmlRoot;
    private string? _parsedHtml;
    private double _lastMeasuredWidth = -1;
    private double _lastRenderedWidth = -1;
    private readonly Dictionary<FontStyleKey, SKTypeface> _typefaceCache = new();

    // Cycle counters: diagnostic only, used to detect a measure/paint loop.
    private int _measureCount;
    private int _paintCount;
    private int _heightSetCount;

    // Diagnostic: count of image-bearing lines rendered during the current Render call.
    private int _renderLineImageCount;

    // Maps an image source to its image bytes, or null when the image is unavailable. Set by
    // the host (a closure over the email's inline-image dictionary). Remote sources are
    // never passed here: the layout engine classifies them as unavailable first, so they
    // never trigger a fetch.
    public Func<string, byte[]?>? ImageProvider
    {
        get => _layoutEngine.ImageProvider;
        set
        {
            if (ReferenceEquals(_layoutEngine.ImageProvider, value))
                return;

            // A new provider belongs to a new email: drop the per-viewer bitmap cache so a
            // cid:signature from the previous email can never leak into the next one.
            _layoutEngine.ImageProvider = value;
            ClearBitmapCache();
        }
    }

    // Per-viewer bitmap cache: the decoded SKBitmap of each image, keyed by source, so a
    // re-layout (e.g. after images arrive) does not re-decode the same bytes.
    private readonly Dictionary<string, SKBitmap> _imageBitmapCache = new(StringComparer.Ordinal);

    /// <summary>
    /// Key identifying a unique font style for caching purposes.
    /// </summary>
    private readonly record struct FontStyleKey(string Family, SKFontStyleWeight Weight, SKFontStyleSlant Slant);

    public static readonly BindableProperty HtmlProperty = BindableProperty.Create(
        nameof(Html),
        typeof(string),
        typeof(HtmlViewer),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnHtmlChanged);

    public string? Html
    {
        get => (string?)GetValue(HtmlProperty);
        set => SetValue(HtmlProperty, value);
    }

    private static void OnHtmlChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is HtmlViewer view && newValue is string html)
        {
            TraceLine($"Html set ({html.Length:N0} chars), reusing parse: {view._parsedHtml == html}");
            view._renderContext.HtmlContent = html;
            // New HTML belongs to a new (or changed) email: drop the per-viewer bitmap cache
            // so a cid:signature from the previous email cannot leak into the next one.
            view.ClearBitmapCache();
            view.ParseAndLayout();
        }
    }

    public Color TextColor
    {
        get => _renderContext.TextColor;
        set => _renderContext.TextColor = value;
    }

    public Color LinkColor
    {
        get => _renderContext.LinkColor;
        set => _renderContext.LinkColor = value;
    }

    public double FontSize
    {
        get => _renderContext.FontSize;
        set
        {
            if (_renderContext.FontSize != value)
            {
                _renderContext.FontSize = value;
            }
        }
    }

    public string FontFamily
    {
        get => _renderContext.FontFamily;
        set
        {
            if (_renderContext.FontFamily != value)
            {
                _renderContext.FontFamily = value;
            }
        }
    }

    /// <summary>
    /// Gets or sets whether text selection is enabled.
    /// </summary>
    public bool IsSelectionEnabled
    {
        get => _renderContext.IsSelectionEnabled;
        set => _renderContext.IsSelectionEnabled = value;
    }

    /// <summary>
    /// Gets or sets whether links are enabled.
    /// </summary>
    public bool IsLinksEnabled
    {
        get => _renderContext.IsLinksEnabled;
        set => _renderContext.IsLinksEnabled = value;
    }

    /// <summary>
    /// Gets or sets the selection start position.
    /// </summary>
    public int SelectionStart
    {
        get => _renderContext.SelectionRange?.Start ?? 0;
        set
        {
            var end = _renderContext.SelectionRange?.End ?? 0;
            _renderContext.SelectionRange = (value, end);
            InvalidateSurface();
        }
    }

    /// <summary>
    /// Gets or sets the selection end position.
    /// </summary>
    public int SelectionEnd
    {
        get => _renderContext.SelectionRange?.End ?? 0;
        set
        {
            var start = _renderContext.SelectionRange?.Start ?? 0;
            _renderContext.SelectionRange = (start, value);
            InvalidateSurface();
        }
    }

    /// <summary>
    /// Occurs when text is selected.
    /// </summary>
#pragma warning disable CS0067 // Event is never used
    public event EventHandler<string>? TextSelected;

    /// <summary>
    /// Occurs when a link is clicked.
    /// </summary>
    public event EventHandler<string>? LinkClicked;
#pragma warning restore CS0067

    /// <summary>
    /// Raised when the desired content height changes (a parse or re-layout produced a
    /// different height than before). A host in a ScrollView can use this to re-measure
    /// the scroll content, because the height is pushed straight to the native canvas
    /// (HeightRequest), which does not make the MAUI layout re-run for this element:
    /// without the re-measure the ScrollView's scroll extent stays at the previous
    /// email's height and the bottom of a taller email becomes unreachable.
    /// </summary>
    public event EventHandler? ContentHeightChanged;

    /// <summary>
    /// Creates a new instance of the HtmlViewer.
    /// </summary>
    public HtmlViewer()
    {
        //InitializeComponent();

        MinimumHeightRequest = 10;
        MinimumWidthRequest = 10;

        _layoutEngine = new LayoutEngine();
        _renderContext = new RenderContext();
        _htmlParser = new HtmlParser();

        BackgroundColor = Colors.White;
        TextColor = Colors.Black;
        LinkColor = Colors.Blue;
        FontSize = 16;
        FontFamily = "Arial";

        PaintSurface += OnPaintSurface;
        IgnorePixelScaling = true;
        VerticalOptions = LayoutOptions.Start;
        HorizontalOptions = LayoutOptions.Start;

        // Decode through the per-viewer bitmap cache so a re-layout does not decode the
        // same image bytes a second time (the layout re-runs on every re-layout pass).
        _layoutEngine.ImageDecoder = DecodeImageCached;
    }

    /// <summary>
    /// Re-lays the current content out at the last rendered width, so that images that
    /// became available (the provider now returns bytes) are laid out and drawn in place.
    /// Call this once the <see cref="ImageProvider"/> has data (e.g. when the email's
    /// inline images have been fetched). A no-op when nothing has been rendered yet.
    /// </summary>
    public void RefreshImages()
    {
        if (_layoutRoot is null || string.IsNullOrEmpty(_renderContext.HtmlContent))
            return;

        var width = _lastRenderedWidth > 0 ? _lastRenderedWidth : Bounds.Width;
        if (width <= 0)
            return;

        var sw = Stopwatch.StartNew();
        var htmlRoot = EnsureParsed();
        if (htmlRoot is not null)
        {
            _layoutRoot = _layoutEngine.Layout(htmlRoot, (float)width);
            _lastRenderedWidth = width;
            sw.Stop();
            TraceLine($"RefreshImages: re-layout(width={width:F0}) {sw.ElapsedMilliseconds} ms");
        }

        ApplyHeightRequest(GetDesiredHeight());
        InvalidateSurface();
    }

    /// <summary>
    /// Decodes image bytes, caching the decoded bitmap by a content hash so a re-layout of
    /// the same email does not decode the same image a second time.
    /// </summary>
    private SKBitmap? DecodeImageCached(byte[] bytes)
    {
        var key = bytes.Length + ":" + System.BitConverter.ToString(bytes, 0, Math.Min(64, bytes.Length));

        lock (_imageBitmapCache)
        {
            if (_imageBitmapCache.TryGetValue(key, out var cached))
                return cached;
        }

        var sw = Stopwatch.StartNew();
        var bitmap = SKBitmap.Decode(bytes);
        sw.Stop();
        TraceLine($"decode image ({bytes.Length:N0} bytes): {sw.ElapsedMilliseconds} ms");
        if (bitmap is null || bitmap.Width == 0 || bitmap.Height == 0)
        {
            bitmap?.Dispose();
            return null;
        }

        lock (_imageBitmapCache)
        {
            _imageBitmapCache[key] = bitmap;
        }

        return bitmap;
    }

    private void ClearBitmapCache()
    {
        lock (_imageBitmapCache)
        {
            foreach (var bitmap in _imageBitmapCache.Values)
                bitmap.Dispose();
            _imageBitmapCache.Clear();
        }
    }

    private double _lastAllocatedWidth = -1;
    private double _lastAllocatedHeight = -1;

    /// <summary>
    /// Called when the size of this element changes.
    /// Ensures the canvas is repainted when the viewer is resized.
    /// Guards against repeated calls with the same size (the layout system can call this
    /// multiple times during a single layout pass), which would queue redundant repaints.
    /// </summary>
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (Math.Abs(width - _lastAllocatedWidth) < 0.1 && Math.Abs(height - _lastAllocatedHeight) < 0.1)
            return;

        _lastAllocatedWidth = width;
        _lastAllocatedHeight = height;
        Debug.WriteLine($"OnSizeAllocated width: {width:F0}, height: {height:F0}");
        InvalidateSurface();
    }

    protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
    {
        _measureCount++;
        if (_measureCount <= 10 || _measureCount % 50 == 0)
            TraceLine($"measure #{_measureCount}: width={widthConstraint:F1}, height={heightConstraint:F1}, lastMeasured={_lastMeasuredWidth:F1}");

        // Check if width constraint has changed
        bool widthChanged = Math.Abs(widthConstraint - _lastMeasuredWidth) > 0.1;
        if (widthChanged)
        {
            _lastMeasuredWidth = widthConstraint;
        }

        // Only perform layout if width has changed AND we have valid width and content
        // If HTML changed but width is the same, ParseAndLayout() already calculated the layout
        if (widthChanged && !string.IsNullOrEmpty(_renderContext.HtmlContent) && widthConstraint != double.PositiveInfinity && widthConstraint > 0)
        {
            try
            {
                var sw = Stopwatch.StartNew();
                var htmlRoot = EnsureParsed();
                var layoutRoot = htmlRoot is null ? null : _layoutEngine.Layout(htmlRoot, (float)widthConstraint);
                sw.Stop();
                if (layoutRoot is not null)
                {
                    _layoutRoot = layoutRoot;
                    _lastRenderedWidth = widthConstraint;
                    var lineBoxCount = 0;
                    void CountLineBoxes(LayoutNode n)
                    {
                        lineBoxCount += n.LineBoxes.Count;
                        foreach (var c in n.Children)
                            CountLineBoxes(c);
                    }
                    CountLineBoxes(layoutRoot);
                    var imageCount = 0;
                    void CountImages(LayoutNode n)
                    {
                        if (n.HtmlNode?.Type == HtmlElementType.Image)
                            imageCount++;
                        foreach (var c in n.Children)
                            CountImages(c);
                    }
                    CountImages(layoutRoot);
                    TraceLine($"measure #{_measureCount}(width={widthConstraint:F0}): parse+layout {sw.ElapsedMilliseconds} ms, height={layoutRoot.Height:F0}, lineBoxes={lineBoxCount}, images={imageCount}");
                }
            }
            catch { }
        }

        var desiredHeight = GetDesiredHeight();
        ApplyHeightRequest(desiredHeight);

        return new Size(widthConstraint, desiredHeight);
    }

    private double GetDesiredHeight()
    {
        double desiredHeight = MinimumHeightRequest;

        if (_layoutRoot != null)
        {
            desiredHeight = _layoutRoot.Height;
        }

        desiredHeight += Margin.Top + Margin.Bottom;

        return desiredHeight;
    }

    /// <summary>
    /// Returns the parse tree of the current HTML, parsing only when the HTML changed.
    /// Parsing a full mail is expensive, so the tree is reused across measure, layout and paint.
    /// </summary>
    private HtmlNode? EnsureParsed()
    {
        var html = _renderContext.HtmlContent;

        if (string.IsNullOrEmpty(html))
        {
            _htmlRoot = null;
            _parsedHtml = null;
            return null;
        }

        if (_htmlRoot is not null && _parsedHtml == html)
            return _htmlRoot;

        var sw = Stopwatch.StartNew();
        _htmlRoot = _htmlParser.Parse(html);
        sw.Stop();
        _parsedHtml = html;
        TraceLine($"parse: {sw.ElapsedMilliseconds} ms for {html.Length:N0} chars");
        return _htmlRoot;
    }

    private void ParseAndLayout()
    {
        var htmlRoot = EnsureParsed();

        if (htmlRoot is null)
        {
            _layoutRoot = null;
        }
        else if (_lastRenderedWidth > 0)
        {
            var sw = Stopwatch.StartNew();
            _layoutRoot = _layoutEngine.Layout(htmlRoot, (float)_lastRenderedWidth);
            sw.Stop();
            TraceLine($"ParseAndLayout: layout(width={_lastRenderedWidth:F0}) {sw.ElapsedMilliseconds} ms");
        }

        var heightSw = Stopwatch.StartNew();
        var desiredHeight = GetDesiredHeight();
        ApplyHeightRequest(desiredHeight);
        heightSw.Stop();

        var invalidateSw = Stopwatch.StartNew();
        InvalidateSurface();
        invalidateSw.Stop();

        TraceLine($"ParseAndLayout done: height {desiredHeight:F0} (applyHeight {heightSw.ElapsedMilliseconds} ms, invalidateSurface {invalidateSw.ElapsedMilliseconds} ms)");
    }

    /// <summary>
    /// Assigning HeightRequest invalidates the measure pass, so assign it only when the height
    /// really changed; otherwise every pass triggers the next one.
    /// </summary>
    private void ApplyHeightRequest(double desiredHeight)
    {
        if (Math.Abs(HeightRequest - desiredHeight) > 0.5)
        {
            _heightSetCount++;
            TraceLine($"heightSet #{_heightSetCount}: {HeightRequest:F0} -> {desiredHeight:F0}");
            HeightRequest = desiredHeight;
            // The HeightRequest only resizes the native canvas; notify the host so the
            // scroll content gets re-measured and the scroll extent follows the height.
            ContentHeightChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
    {
        if (e.Surface == null)
            return;

        _paintCount++;
        if (_paintCount <= 10 || _paintCount % 50 == 0)
        {
            var canvasSize = e.Surface.Canvas.DeviceClipBounds;
            TraceLine($"paint #{_paintCount}: canvas={canvasSize.Width}x{canvasSize.Height}, bounds={Bounds.Width:F1}x{Bounds.Height:F1}, lastRenderedW={_lastRenderedWidth:F1}, layoutH={_layoutRoot?.Height:F0}");
        }

        // Get the actual rendered width from bounds
        var currentWidth = Bounds.Width;

        // Validate currentWidth - it should be > 0
        if (currentWidth <= 0)
        {
            // If Bounds.Width is invalid, use canvas width as fallback
            currentWidth = e.Surface.Canvas.DeviceClipBounds.Width > 0
                ? e.Surface.Canvas.DeviceClipBounds.Width
                : 800;
        }

        // Check if width has changed since last render or layout is dirty
        var needsLayout = Math.Abs(currentWidth - _lastRenderedWidth) > 0.1;

        if (needsLayout && !string.IsNullOrEmpty(_renderContext.HtmlContent) && currentWidth > 0)
        {
            try
            {
                var sw = Stopwatch.StartNew();
                var htmlRoot = EnsureParsed();
                if (htmlRoot is not null)
                {
                    _layoutRoot = _layoutEngine.Layout(htmlRoot, (float)currentWidth);
                    _lastRenderedWidth = currentWidth;
                    sw.Stop();
                    TraceLine($"paint #{_paintCount}(width={currentWidth:F0}): parse+layout {sw.ElapsedMilliseconds} ms, height={GetDesiredHeight():F0}");
                }
            }
            catch { }
        }

        // Always render - either with existing layout or clear canvas
        var renderSw = Stopwatch.StartNew();
        Render(e.Surface.Canvas);
        renderSw.Stop();
        if (renderSw.ElapsedMilliseconds > 50 || _paintCount <= 10)
            TraceLine($"paint #{_paintCount}: render {renderSw.ElapsedMilliseconds} ms");
    }

    private string GetTextFromHtmlNode(HtmlNode node, int start, int end)
    {
        if (node.Type == HtmlElementType.Text)
        {
            var text = node.TextContent ?? string.Empty;
            return (start >= 0 && end <= text.Length) ? text[start..end] : text;
        }

        var result = new System.Text.StringBuilder();
        foreach (var child in node.Children)
            result.Append(GetTextFromHtmlNode(child, start, end));

        return result.ToString();
    }

    public string GetSelectedText()
    {
        if (_renderContext.SelectionRange == null || _htmlRoot == null)
            return string.Empty;

        var (start, end) = _renderContext.SelectionRange.Value;
        return (start == -1 || end == -1) ? string.Empty : GetTextFromHtmlNode(_htmlRoot, start, end);
    }

    public void ClearSelection()
    {
        SelectionStart = -1;
        SelectionEnd = -1;
        _renderContext.SelectionRange = null;
        InvalidateSurface();
    }

    // Maximum recursion depth for RenderNode: prevents infinite recursion when the layout
    // tree has a cycle (a node that is its own ancestor). A legitimate email layout is
    // never deeper than this (the deepest marketing-email table nesting is ~30 levels).
    private const int MaxRenderDepth = 200;

    private void Render(SKCanvas canvas)
    {
        canvas.Clear(BackgroundColor.ParseColorString());
        if (_layoutRoot == null)
            return;

        _renderLineImageCount = 0;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        RenderNode(canvas, _layoutRoot, 0, 0, depth: 0);
        sw.Stop();
        if (sw.ElapsedMilliseconds > 50 || _renderLineImageCount > 3)
            TraceLine($"Render: {sw.ElapsedMilliseconds} ms, imageLinesRendered={_renderLineImageCount}");
    }

    private void RenderNode(SKCanvas canvas, LayoutNode node, double offsetX, double offsetY, int depth)
    {
        if (depth > MaxRenderDepth)
        {
            // Layout tree cycle detected (a node is its own ancestor): skip this subtree
            // instead of recursing infinitely. Log once so the cycle can be found.
            TraceLine($"RenderNode: depth {depth} exceeds {MaxRenderDepth}, skipping subtree at offset ({offsetX:F0},{offsetY:F0})");
            return;
        }

        // Render background and borders
        if (node.BackgroundColor is not null)
        {
            var bgX = (float)(offsetX + node.BorderLeftWidth);
            var bgY = (float)(offsetY + node.BorderTopWidth);
            var bgWidth = (float)(node.Width - node.BorderLeftWidth - node.BorderRightWidth);
            var bgHeight = (float)(node.Height - node.BorderTopWidth - node.BorderBottomWidth);

            if (bgWidth > 0 && bgHeight > 0)
                canvas.DrawRect(bgX, bgY, bgWidth, bgHeight, node.BackgroundColor.ParseColorString());
        }

        DrawBorders(canvas, offsetX, offsetY, node);

        // Render list marker if applicable
        if (node.HtmlNode?.Type == HtmlElementType.ListItem)
            RenderListMarker(canvas, node, offsetX, offsetY);

        // Calculate content offsets
        var contentOffsetX = offsetX + node.PaddingLeft + node.BorderLeftWidth;
        var contentOffsetY = offsetY + node.PaddingTop + node.BorderTopWidth;
        var isListItem = node.HtmlNode?.Type == HtmlElementType.ListItem;
        var markerWidthOffset = isListItem ? node.FontSize * 1.5 : 0;

        // Render block children first (they are positioned absolutely). Image children are
        // not drawn here: they are inline objects, so the line that contains them draws
        // them in place (the span loop in RenderLine), which keeps the image on the line
        // even when the line is rendered through a child's LineBoxes.
        foreach (var child in node.Children)
        {
            if (child.LayoutType == LayoutType.Block)
            {
                RenderNode(canvas, child, offsetX + child.X, offsetY + child.Y, depth + 1);
            }
        }

        // Render inline content: recurse through inline children until we reach text nodes or LineBoxes
        RenderInlineContent(canvas, node, contentOffsetX + markerWidthOffset, contentOffsetY, depth);
    }

    /// <summary>
    /// Finds a child LineBox that matches the parent LineBox based on text content and X position.
    /// Returns (child, lineBox) if found, null otherwise.
    /// </summary>
    private (LayoutNode, LineBox)? FindChildLineBox(LayoutNode node, LineBox parentLineBox)
    {
        // First try: exact match by text and X position
        foreach (var child in node.Children)
        {
            if (child.LayoutType == LayoutType.Inline && child.LineBoxes.Count > 0)
            {
                foreach (var lineBox in child.LineBoxes)
                {
                    if (lineBox.Text == parentLineBox.Text &&
                        Math.Abs((child.X + lineBox.X) - parentLineBox.X) < 0.01)
                    {
                        return (child, lineBox);
                    }
                }
            }
        }

        // Second try: match by text only (in case X position is slightly off due to layout)
        foreach (var child in node.Children)
        {
            if (child.LayoutType == LayoutType.Inline && child.LineBoxes.Count > 0)
            {
                foreach (var lineBox in child.LineBoxes)
                {
                    if (lineBox.Text == parentLineBox.Text && !string.IsNullOrEmpty(lineBox.Text))
                    {
                        return (child, lineBox);
                    }
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Renders inline content. Renders LineBoxes if the node has them, otherwise recurses into children.
    /// When rendering parent LineBoxes, we use them for positioning but render children for styling.
    /// </summary>
    private void RenderInlineContent(SKCanvas canvas, LayoutNode node, double offsetX, double offsetY, int depth)
    {
        if (depth > MaxRenderDepth)
            return;

        // If this node has LineBoxes (it's a leaf or contains inline text that was laid out), render them
        if (node.LineBoxes.Count > 0)
        {
            // Check if any children have their own LineBoxes (inline elements like <strong>, <a>, etc.)
            var hasInlineChildrenWithLineBoxes = node.Children.Any(c =>
                c.LayoutType == LayoutType.Inline && c.LineBoxes.Count > 0);

            if (hasInlineChildrenWithLineBoxes)
            {
                // Parent has LineBoxes (including empty ones from <br/>), but children also have LineBoxes for styling
                // For each parent LineBox, check if a child covers it. If yes, render child (styled). If no, render parent (plain/empty).
                foreach (var parentLineBox in node.LineBoxes)
                {
                    // Find child LineBox matching this parent LineBox by text and X position
                    var childLineBox = FindChildLineBox(node, parentLineBox);

                    if (childLineBox != null)
                    {
                        // Render child LineBox (styled text) using parent's Y position
                        var (child, cb) = childLineBox.Value;
                        RenderLine(canvas, cb, offsetX + parentLineBox.X, offsetY + parentLineBox.Y, child);
                    }
                    else
                    {
                        // No matching child - render parent (plain text or empty line from <br/>)
                        RenderLine(canvas, parentLineBox, offsetX + parentLineBox.X, offsetY + parentLineBox.Y, node);
                    }
                }
            }
            else
            {
                // No inline children with their own LineBoxes - render all parent LineBoxes
                foreach (var lineBox in node.LineBoxes)
                {
                    RenderLine(canvas, lineBox, offsetX + lineBox.X, offsetY + lineBox.Y, node);
                }
            }
        }
        else
        {
            // Otherwise recurse into children (container node)
            foreach (var child in node.Children)
            {
                if (child.LayoutType == LayoutType.Inline)
                {
                    // Recurse into inline child with its offset
                    RenderInlineContent(canvas, child, offsetX + child.X, offsetY + child.Y, depth + 1);
                }
                else if (child.LayoutType == LayoutType.None && child.HtmlNode?.Type == HtmlElementType.Text)
                {
                    // Text node - it should have LineBoxes from the parent's layout, but if not, skip
                    // (Text nodes don't have their own LineBoxes; they're part of the parent's inline flow)
                }
            }
        }
    }

    /// <summary>
    /// Draws a laid-out image node at its position (X, Y = line top + baseline - height):
    /// the decoded bitmap when the image is available, otherwise a gray rounded placeholder
    /// box with the alt text centered. Remote and unknown sources are never fetched, so they
    /// always take the placeholder path.
    /// </summary>
    internal static void RenderImageNode(SKCanvas canvas, LayoutNode node, double x, double y)
    {
        var width = node.ImageWidth;
        var height = node.ImageHeight;
        if (width <= 0 || height <= 0)
            return;

        if (node.ImageAvailable && node.ImageBitmap is { } bitmap)
        {
            using var paint = new SKPaint { IsAntialias = true };
            var rect = new SKRect((float)x, (float)y, (float)(x + width), (float)(y + height));
            var sampling = new SKSamplingOptions(SKFilterMode.Linear);
            canvas.DrawBitmap(bitmap, rect, sampling, paint);
            return;
        }

        DrawImagePlaceholder(canvas, node, x, y, width, height);
    }

    /// <summary>
    /// Draws the image (or its placeholder) with its bottom on the given baseline: the
    /// image top is the baseline minus the image height, the CSS rule for inline replaced
    /// elements. Returns the X after the image so the caller can continue the line.
    /// </summary>
    internal static double RenderImageAtBaseline(SKCanvas canvas, LayoutNode imageNode, double x, float baseline)
    {
        var width = imageNode.ImageWidth;
        var height = imageNode.ImageHeight;
        if (width <= 0 || height <= 0)
            return x;

        // Diagnostic: log when the X position is unreasonably large (>10000px), so a
        // broken layout (a node positioned at a garbage X) can be found.
        if (Math.Abs(x) > 10000)
            TraceLine($"RenderImageAtBaseline: x={x:F0}, baseline={baseline:F0}, w={width:F0}, h={height:F0}, src='{imageNode.Src}'");

        RenderImageNode(canvas, imageNode, x, baseline - height);
        return x + width;
    }

    /// <summary>
    /// Builds the map of object-character position (line-relative index) to the style span
    /// that stands for it (a span whose source node is the image), for lines that contain
    /// image object characters. Returns null when the line has no image, so the plain text
    /// path stays untouched.
    /// </summary>
    internal static Dictionary<int, LineBox.InlineStyleSpan>? BuildLineImageMap(LineBox line)
    {
        if (line.Text.IndexOf('\uFFFC') < 0)
            return null;

        var map = new Dictionary<int, LineBox.InlineStyleSpan>();
        foreach (var span in line.StyleSpans)
        {
            if (span.Length == 0)
                continue;

            // The object character may stand for an image the span's source wraps (an
            // <a> or other inline container around an icon) rather than the image
            // itself; resolve the image the span represents before mapping it.
            var imageSource = ResolveImageSource(span.SourceNode);
            if (imageSource is null)
                continue;

            var start = line.Text.IndexOf('\uFFFC', span.StartIndex);
            if (start < 0 || start >= span.StartIndex + span.Length)
                continue;

            // One object character per image span (a line holds one image between words at
            // most); the first one wins when an image is drawn alone on the line. When the
            // span's source wraps the image (a link), point the entry at the image node so
            // the renderer draws its bitmap instead of the object glyph.
            if (!map.ContainsKey(start))
                map[start] = imageSource == span.SourceNode
                    ? span
                    : new LineBox.InlineStyleSpan
                    {
                        StartIndex = span.StartIndex,
                        Length = span.Length,
                        BaselineOffset = span.BaselineOffset,
                        SourceNode = imageSource
                    };
        }

        return map;
    }

    /// <summary>
    /// Returns the image a style span represents: the span's source when that source is
    /// an image, or the first image among the source's descendants when the source wraps
    /// one (an <c>&lt;a&gt;</c> or other inline container around an icon);
    /// <see langword="null"/> when the span does not represent an image.
    /// </summary>
    internal static LayoutNode? ResolveImageSource(LayoutNode? source)
    {
        if (source is null)
            return null;
        if (source.HtmlNode?.Type == HtmlElementType.Image)
            return source;

        foreach (var child in source.Children)
        {
            var found = ResolveImageSource(child);
            if (found is not null)
                return found;
        }

        return null;
    }

    /// <summary>
    /// Draws a text run that may contain image object characters (U+FFFC): the text runs
    /// are drawn with the given font and paint, each object character is replaced by the
    /// image it stands for (drawn with its bottom on the span baseline), and the returned
    /// X is advanced by the image width. With no object character this reduces to a plain
    /// <c>DrawText</c> plus its measured width.
    /// </summary>
    internal static double DrawTextWithImages(SKCanvas canvas, SKFont font, LineBox line, Dictionary<int, LineBox.InlineStyleSpan>? imageMap, string text, double x, float baseline, SKPaint paint, int lineIndex, double letterSpacing = 0)
    {
        var cursor = x;
        var i = 0;
        while (i < text.Length)
        {
            if (imageMap is not null && text[i] == '\uFFFC' && imageMap.TryGetValue(lineIndex + i, out var span))
            {
                var imageNode = span.SourceNode!;
                // Diagnostic: log when the cursor position is unreasonably large (>10000px)
                if (Math.Abs(cursor) > 10000)
                    TraceLine($"DrawTextWithImages: cursor={cursor:F0}, imageX={cursor}, imageW={imageNode.ImageWidth:F0}, src='{imageNode.Src}'");
                cursor = RenderImageAtBaseline(canvas, imageNode, cursor, baseline - (float)span.BaselineOffset);
                // Advance past the object character: without this the loop redraws the
                // same image forever (the index never moves), which is exactly the
                // ZorgDomein hang. The else-branch advances i on its own (run scan);
                // this branch must do it explicitly.
                i++;
            }
            else
            {
                var runStart = i;
                while (i < text.Length && (imageMap is null || text[i] != '\uFFFC' || !imageMap.ContainsKey(lineIndex + i)))
                    i++;

                var run = text.Substring(runStart, i - runStart);
                if (letterSpacing != 0)
                {
                    cursor += DrawTextSpaced(canvas, font, run, cursor, baseline, paint, letterSpacing);
                }
                else
                {
                    canvas.DrawText(run, (float)cursor, baseline, SKTextAlign.Left, font, paint);
                    cursor += font.MeasureText(run);
                }
            }
        }

        return cursor;
    }

    /// <summary>
    /// Measures text with CSS letter-spacing applied: every glyph advances by its own width
    /// plus the extra tracking after each glyph but the last. SkiaSharp exposes no
    /// letter-spacing on <see cref="SKFont"/>, so measurement and drawing both go through
    /// per-glyph advances (<see cref="DrawTextSpaced"/>) to keep layout widths and the
    /// drawn text identical.
    /// </summary>
    internal static double MeasureTextSpaced(SKFont font, ReadOnlySpan<char> text, double letterSpacing)
    {
        if (letterSpacing == 0)
            return font.MeasureText(text);

        var width = 0.0;
        for (var i = 0; i < text.Length; i++)
        {
            width += font.MeasureText(text.Slice(i, 1));
            if (i < text.Length - 1)
                width += letterSpacing;
        }
        return width;
    }

    /// <summary>
    /// Draws text glyph by glyph with CSS letter-spacing and returns the drawn width; the
    /// advance matches <see cref="MeasureTextSpaced"/> exactly.
    /// </summary>
    internal static double DrawTextSpaced(SKCanvas canvas, SKFont font, string text, double x, float baseline, SKPaint paint, double letterSpacing)
    {
        var cursor = x;
        for (var i = 0; i < text.Length; i++)
        {
            var glyph = text.Substring(i, 1);
            canvas.DrawText(glyph, (float)cursor, baseline, SKTextAlign.Left, font, paint);
            cursor += font.MeasureText(glyph);
            if (i < text.Length - 1)
                cursor += letterSpacing;
        }
        return cursor - x;
    }

    /// <summary>
    /// Measures a text run that may contain image object characters, substituting the image
    /// width for each object character it stands for (see <see cref="DrawTextWithImages"/>).
    /// </summary>
    internal static double MeasureTextWithImages(string text, SKFont font, LineBox line, Dictionary<int, LineBox.InlineStyleSpan> imageMap, int lineIndex, double letterSpacing = 0)
    {
        if (text.IndexOf('\uFFFC') < 0)
            return MeasureTextSpaced(font, text, letterSpacing);

        // The image map is keyed by absolute position in the line text (the run starts at
        // lineIndex), so look it up with the line-relative index; an index relative to
        // this run would miss every entry when lineIndex > 0 (the selection path),
        // leaving the object character measured as a normal glyph.
        var width = 0.0;
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == '\uFFFC' && imageMap.TryGetValue(lineIndex + i, out var span))
            {
                width += span.SourceNode?.ImageWidth > 0 ? span.SourceNode!.ImageWidth : font.MeasureText("\uFFFC");
                i++;
            }
            else
            {
                var runStart = i;
                while (i < text.Length && (text[i] != '\uFFFC' || !imageMap.ContainsKey(lineIndex + i)))
                    i++;
                width += MeasureTextSpaced(font, text.AsSpan(runStart, i - runStart), letterSpacing);
            }
        }

        return width;
    }

    /// <summary>
    /// Draws the placeholder for a missing image: a rounded gray box with the alt text
    /// centered, so a remote or unknown <c>src</c> is visible instead of a silent gap.
    /// </summary>
    internal static void DrawImagePlaceholder(SKCanvas canvas, LayoutNode node, double x, double y, double width, double height)
    {
        var rect = new SKRect((float)x, (float)y, (float)(x + width), (float)(y + height));

        using var boxPaint = new SKPaint
        {
            IsAntialias = true,
            Color = SKColor.Parse("#D9D9D9"),
            Style = SKPaintStyle.Fill
        };
        canvas.DrawRoundRect(rect, 4, 4, boxPaint);

        using var strokePaint = new SKPaint
        {
            IsAntialias = true,
            Color = SKColor.Parse("#BFBFBF"),
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1
        };
        canvas.DrawRoundRect(rect, 4, 4, strokePaint);

        // Centered alt text (the node's alt, or nothing when it has none).
        var alt = node.Alt;
        if (string.IsNullOrWhiteSpace(alt))
            return;

        using var altFont = new SKFont(SKTypeface.Default)
        {
            Size = (float)Math.Clamp(node.FontSize, 10, 14)
        };
        var textWidth = altFont.MeasureText(alt);
        var textX = x + (width - textWidth) / 2;
        var textY = y + height / 2 + (altFont.Metrics.Descent + altFont.Metrics.Ascent) / 2;

        // Diagnostic: log when the coordinates are unreasonably large (>10000px), so a
        // broken layout (a node positioned at a garbage X) can be found.
        if (Math.Abs(textX) > 10000 || Math.Abs(textY) > 10000)
            TraceLine($"DrawImagePlaceholder: x={x:F0}, y={y:F0}, w={width:F0}, h={height:F0}, textX={textX:F0}, textY={textY:F0}, alt='{alt}'");

        using var altPaint = new SKPaint
        {
            IsAntialias = true,
            Color = SKColor.Parse("#767676")
        };
        canvas.DrawText(alt, (float)textX, (float)textY, SKTextAlign.Left, altFont, altPaint);
    }

    private void RenderInlineNode(SKCanvas canvas, LayoutNode node, double offsetX, double offsetY, int depth)
    {
        if (depth > MaxRenderDepth)
            return;

        if (node.LineBoxes.Count > 0)
        {
            foreach (var line in node.LineBoxes)
                RenderLine(canvas, line, offsetX + line.X, offsetY + line.Y, node);
        }
        else
        {
            foreach (var child in node.Children)
            {
                if (child.LayoutType == LayoutType.Inline)
                    RenderInlineNode(canvas, child, offsetX + child.X, offsetY + child.Y, depth + 1);
                else if (child.LayoutType == LayoutType.None && child.HtmlNode?.Type == HtmlElementType.Text)
                    RenderTextNode(canvas, child, offsetX + child.X, offsetY + child.Y, node);
            }
        }
    }

    private void RenderTextNode(SKCanvas canvas, LayoutNode node, double offsetX, double offsetY, LayoutNode? parentNode = null)
    {
        foreach (var line in node.LineBoxes)
        {
            var styleNode = parentNode ?? node;
            RenderLine(canvas, line, offsetX + line.X, offsetY + line.Y, styleNode);
        }
    }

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
    /// Creates a Skia font for a layout node (family, weight, slant, size).
    /// </summary>
    private SKFont CreateNodeFont(LayoutNode node)
    {
        var fontFamily = node.FontFamily ?? _renderContext.FontFamily;
        var fontWeight = node.FontBold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal;
        var fontSlant = node.FontItalic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright;
        var typeface = GetOrCreateTypeface(fontFamily, fontWeight, fontSlant);
        return new SKFont(typeface) { Size = (float)node.FontSize };
    }

    /// <summary>
    /// Draws the box of a styled inline span (background, border, corner radius) behind its
    /// text, sized to the text plus the span's padding and border. Marketing emails build
    /// their CTA buttons as an inline &lt;a&gt; with background-color, padding and
    /// border-radius; RenderNode paints block backgrounds only, so without this the box -
    /// and with it a white-on-white CTA label - is never visible.
    /// </summary>
    private void DrawSpanBox(SKCanvas canvas, LayoutNode node, string text, double x, float baseline)
    {
        var padL = node.PaddingLeft;
        var padR = node.PaddingRight;
        var padT = node.PaddingTop;
        var padB = node.PaddingBottom;
        var bL = node.BorderLeftWidth;
        var bR = node.BorderRightWidth;
        var bT = node.BorderTopWidth;
        var bB = node.BorderBottomWidth;

        var hasBox = node.BackgroundColor is not null
            || node.CornerRadius > 0
            || padL + padR + padT + padB > 0
            || bL + bR + bT + bB > 0;
        if (!hasBox)
            return;

        using var font = CreateNodeFont(node);
        var metrics = font.Metrics;
        var ascent = metrics.Ascent < 0 ? -metrics.Ascent : 0;
        var descent = metrics.Descent > 0 ? metrics.Descent : 0;
        var textWidth = node.LetterSpacing != 0
            ? MeasureTextSpaced(font, text, node.LetterSpacing)
            : font.MeasureText(text);

        var boxX = (float)(x - padL - bL);
        var boxY = (float)(baseline - ascent - padT - bT);
        var boxW = (float)(textWidth + padL + padR + bL + bR);
        var boxH = (float)(ascent + descent + padT + padB + bT + bB);
        var rect = new SKRect(boxX, boxY, boxX + boxW, boxY + boxH);
        var radius = (float)Math.Min(node.CornerRadius, Math.Min(boxW, boxH) / 2);

        if (node.BackgroundColor is not null)
        {
            using var bgPaint = new SKPaint { IsAntialias = true, Color = node.BackgroundColor.ParseColorString() };
            if (radius > 0)
                canvas.DrawRoundRect(rect, radius, radius, bgPaint);
            else
                canvas.DrawRect(rect, bgPaint);
        }

        var borderColor = node.BorderTopColor ?? node.BorderLeftColor ?? node.BorderRightColor ?? node.BorderBottomColor ?? node.BackgroundColor;
        if (borderColor is not null && bL + bR + bT + bB > 0)
        {
            // Stroke centred on the rect edge would put half the border outside the box;
            // inset by half the widths so the border stays inside.
            var inset = (float)((bL + bR + bT + bB) / 4);
            var insetRect = new SKRect(boxX + inset, boxY + inset, boxX + boxW - inset, boxY + boxH - inset);
            using var borderPaint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = borderColor.ParseColorString() };
            if (radius > 0)
                canvas.DrawRoundRect(insetRect, radius, radius, borderPaint);
            else
                canvas.DrawRect(insetRect, borderPaint);
        }
    }

    /// <summary>
    /// Draws a single styled text span (text plus its underline/strikethrough decoration)
    /// and returns the drawn width so the caller can advance the X position.
    /// </summary>
    private double DrawSpan(SKCanvas canvas, SKFont font, string text, double x, float baseline, LayoutNode sourceNode, SKPaint paint, bool isLink)
    {
        var letterSpacing = sourceNode.LetterSpacing;
        double width;
        if (letterSpacing != 0)
        {
            width = DrawTextSpaced(canvas, font, text, x, baseline, paint, letterSpacing);
        }
        else
        {
            canvas.DrawText(text, (float)x, baseline, SKTextAlign.Left, font, paint);
            width = font.MeasureText(text);
        }

        if (sourceNode.TextDecoration != TextDecoration.None)
        {
            var decorationY = sourceNode.TextDecoration == TextDecoration.LineThrough
                ? baseline - (float)(sourceNode.FontSize * 0.2)
                : baseline + (float)(sourceNode.FontSize * 0.1);
            canvas.DrawLine((float)x, decorationY, (float)(x + width), decorationY, paint.Color);
        }

        // Add underline for links if no text decoration (drawn in the text colour, so a
        // styled link keeps a consistent colour with its underline). An explicit
        // 'text-decoration: none' (the CTA-button pattern) opts out of the underline.
        if (isLink && !sourceNode.TextDecorationExplicit && sourceNode.TextDecoration == TextDecoration.None)
        {
            var underlineY = baseline + (float)(sourceNode.FontSize * 0.1);
            canvas.DrawLine((float)x, underlineY, (float)(x + width), underlineY, paint.Color);
        }

        return width;
    }

    private void RenderLine(SKCanvas canvas, LineBox line, double x, double y, LayoutNode node)
    {
        // Note: We don't skip empty lines - they still reserve vertical space for proper layout

        if (!string.IsNullOrEmpty(line.Text))
        {
            using var font = CreateNodeFont(node);

            // Map of object character (line index) -> image span, so the span loop can draw
            // the image in place of the object character and skip decorations on it.
            var lineImageMap = BuildLineImageMap(line);

            // Diagnostic: when a line contains an image object character, log how many
            // times this line is being rendered, its X offset, its text length and the total
            // number of object characters in it. A line being drawn at a huge X (the cause
            // of the cursor marching to X=10000+) means either the line is rendered many
            // times (count grows) or a single line's text holds a huge run of object chars
            // (objectCount grows). This distinguishes the two without dumping the text.
            if (lineImageMap is not null && lineImageMap.Count > 0)
            {
                _renderLineImageCount++;
                var objectCount = 0;
                foreach (var c in line.Text)
                    if (c == '\uFFFC')
                        objectCount++;
                // Log every call (not just first 8): the hang means the same line is
                // rendered many times, and we need to see the x argument (offsetX + lineBox.X)
                // for each call to distinguish "one call with huge x" from "many calls with
                // increasing x".
                TraceLine($"RenderLine #img{_renderLineImageCount}: x={x:F0}, y={y:F0}, lineX={line.X:F0}, lineW={line.Width:F0}, textLen={line.Text.Length}, spans={line.StyleSpans.Count}, imgMap={lineImageMap.Count}, objectChars={objectCount}");
            }

            // Render text with per-span styling using StyleSpans
            if (line.StyleSpans.Count > 0)
            {
                // StyleSpans are always built in ascending StartIndex order, so they can be
                // rendered in list order without sorting.
                var currentX = x;
                var textIndex = 0;

                foreach (var span in line.StyleSpans)
                {
                    // Validate span bounds
                    if (span.StartIndex < 0 || span.StartIndex > line.Text.Length)
                        continue;
                    if (span.StartIndex + span.Length > line.Text.Length)
                        continue;

                    // Render gap before this span with unstyled text (drawing any image
                    // object characters it contains in place of the object glyph)
                    if (textIndex < span.StartIndex)
                    {
                        var gapLength = span.StartIndex - textIndex;
                        var gapText = line.Text.Substring(textIndex, gapLength);
                        using var gapPaint = new SKPaint
                        {
                            IsAntialias = true,
                            Color = node.TextColor?.ParseColorString() ?? _renderContext.TextColor.ParseColorString()
                        };
                        currentX = DrawTextWithImages(canvas, font, line, lineImageMap, gapText, currentX, (float)(y + line.Baseline), gapPaint, textIndex, node.LetterSpacing);
                        textIndex = span.StartIndex;
                    }

                    // Render the styled span with its own font and baseline offset, so
                    // mixed font-size lines are baseline-aligned per span.
                    var spanText = line.Text.Substring(span.StartIndex, span.Length);
                    var sourceNode = span.SourceNode ?? node;

                    using var paint = new SKPaint
                    {
                        IsAntialias = true,
                        Color = sourceNode.TextColor?.ParseColorString() ?? _renderContext.TextColor.ParseColorString()
                    };

                    // Apply link color if the source node has href: the text colour wins when
                    // one is set (own or inherited, e.g. white CTA text on a dark button);
                    // the link colour is only the fallback for uncoloured text.
                    var isSpanLink = sourceNode.Href is not null && _renderContext.IsLinksEnabled;
                    if (isSpanLink && sourceNode.TextColor is null)
                        paint.Color = _renderContext.LinkColor.ParseColorString();

                    // Reuse the line font when the span's source is the node itself to
                    // avoid a redundant font creation; otherwise create the span's own
                    // font and dispose it when this span is done.
                    var spanBaseline = (float)(y + line.Baseline + span.BaselineOffset);

                    // Paint the span's box (background, border, corner radius - the CTA-button
                    // pattern) behind its text: RenderNode paints block backgrounds only, so an
                    // inline box would otherwise be invisible. The line's own node is skipped:
                    // its block background was already painted by RenderNode.
                    if (!ReferenceEquals(sourceNode, node))
                        DrawSpanBox(canvas, sourceNode, spanText, currentX, spanBaseline);

                    if (lineImageMap is not null)
                    {
                        // The span text can contain image object characters (U+FFFC): draw
                        // the text runs with the span styling, then each image at its
                        // position, and advance X by the image width. No text decorations
                        // are drawn on the object character itself.
                        currentX = DrawTextWithImages(canvas, ReferenceEquals(sourceNode, node) ? font : CreateNodeFont(sourceNode), line, lineImageMap, spanText, currentX, spanBaseline, paint, span.StartIndex, sourceNode.LetterSpacing);
                    }
                    else if (ReferenceEquals(sourceNode, node))
                    {
                        currentX += DrawSpan(canvas, font, spanText, currentX, spanBaseline, sourceNode, paint, isSpanLink);
                    }
                    else
                    {
                        using var spanFont = CreateNodeFont(sourceNode);
                        currentX += DrawSpan(canvas, spanFont, spanText, currentX, spanBaseline, sourceNode, paint, isSpanLink);
                    }

                    textIndex = span.StartIndex + span.Length;
                }

                // Render remaining text after last span (with any image object characters)
                if (textIndex < line.Text.Length)
                {
                    var remainingText = line.Text.Substring(textIndex);
                    using var remainingPaint = new SKPaint
                    {
                        IsAntialias = true,
                        Color = node.TextColor?.ParseColorString() ?? _renderContext.TextColor.ParseColorString()
                    };
                    currentX = DrawTextWithImages(canvas, font, line, lineImageMap, remainingText, currentX, (float)(y + line.Baseline), remainingPaint, textIndex, node.LetterSpacing);
                }
            }
            else
            {
                // No style spans - render entire line with node styling
                var isLinkNode = node.Href is not null;

                using var paint = new SKPaint
                {
                    IsAntialias = true,
                    Color = node.TextColor?.ParseColorString() ?? _renderContext.TextColor.ParseColorString()
                };

                if (isLinkNode && _renderContext.IsLinksEnabled && node.TextColor is null)
                    paint.Color = _renderContext.LinkColor.ParseColorString();

                // An inline node's own box (CTA-button pattern): paint it behind the text.
                if (node.LayoutType != LayoutType.Block)
                    DrawSpanBox(canvas, node, line.Text, x, (float)(y + line.Baseline));

                if (node.LetterSpacing != 0)
                {
                    DrawTextSpaced(canvas, font, line.Text, x, (float)(y + line.Baseline), paint, node.LetterSpacing);
                }
                else
                {
                    canvas.DrawText(line.Text, (float)x, (float)(y + line.Baseline), SKTextAlign.Left, font, paint);
                }

                if (node.TextDecoration != TextDecoration.None)
                {
                    var decorationY = node.TextDecoration switch
                    {
                        TextDecoration.Underline => (float)(y + line.Baseline + node.FontSize * 0.1),
                        TextDecoration.LineThrough => (float)(y + line.Baseline - node.FontSize * 0.2),
                        _ => (float)(y + line.Baseline + node.FontSize * 0.1)
                    };

                    canvas.DrawLine((float)x, decorationY, (float)(x + line.Width), decorationY, paint.Color);
                }

                if (isLinkNode && _renderContext.IsLinksEnabled && !node.TextDecorationExplicit && node.TextDecoration == TextDecoration.None)
                {
                    var underlineY = (float)(y + line.Baseline + node.FontSize * 0.1);
                    canvas.DrawLine((float)x, underlineY, (float)(x + line.Width), underlineY, paint.Color);
                }
            }

            if (_renderContext.IsSelectionEnabled && _renderContext.SelectionRange.HasValue)
            {
                var (start, end) = _renderContext.SelectionRange.Value;
                var lineStart = line.StartCharIndex;
                var lineEnd = line.EndCharIndex;

                if (start < lineEnd && end > lineStart)
                {
                    var selectStart = Math.Max(start, lineStart);
                    var selectEnd = Math.Min(end, lineEnd);
                    var selectLength = selectEnd - selectStart;

                    if (selectLength > 0 && selectStart - lineStart < line.Text.Length)
                    {
                        var selectionText = line.Text.Substring(selectStart - lineStart, Math.Min(selectLength, line.Text.Length - (selectStart - lineStart)));
                        // A selection that includes an image object character is measured
                        // with the image width, so the highlight box fits the image.
                        var selectionWidth = BuildLineImageMap(line) is { } selectionImageMap
                            ? MeasureTextWithImages(selectionText, font, line, selectionImageMap, selectStart - lineStart, node.LetterSpacing)
                            : MeasureTextSpaced(font, selectionText, node.LetterSpacing);
                        var selectionY = y - (float)(node.FontSize * 0.25f);

                        using var selectionPaint = new SKPaint
                        {
                            IsAntialias = true,
                            Color = node.TextColor?.ParseColorString() ?? _renderContext.TextColor.ParseColorString()
                        };

                        canvas.DrawRect((float)x, (float)selectionY, (float)selectionWidth, (float)(node.FontSize * 1.25f), _renderContext.SelectionColor.ParseColorString());
                        if (node.LetterSpacing != 0)
                        {
                            DrawTextSpaced(canvas, font, selectionText, x, (float)(y + line.Baseline), selectionPaint, node.LetterSpacing);
                        }
                        else
                        {
                            canvas.DrawText(selectionText, (float)x, (float)(y + line.Baseline), SKTextAlign.Left, font, selectionPaint);
                        }
                    }
                }
            }
        }
    }

    private void RenderListMarker(SKCanvas canvas, LayoutNode node, double offsetX, double offsetY)
    {
        var markerX = offsetX + node.PaddingLeft;
        var markerY = offsetY + node.PaddingTop + node.FontSize;

        using var font = new SKFont(SKTypeface.Default) { Size = (float)node.FontSize };
        using var paint = new SKPaint { IsAntialias = true, Color = _renderContext.TextColor.ParseColorString() };

        var listStyle = node.ListStyleType?.ToLowerInvariant() ?? "disc";
        var markerText = listStyle switch
        {
            "disc" => "•",
            "circle" => "◦",
            "square" => "◼",
            "decimal" => $"{node.ListItemIndex}.",
            "lower-roman" => ToLowerRoman(node.ListItemIndex),
            "upper-roman" => ToUpperRoman(node.ListItemIndex),
            "lower-alpha" => ToLowerAlpha(node.ListItemIndex),
            "upper-alpha" => ToUpperAlpha(node.ListItemIndex),
            _ => "•"
        };

        canvas.DrawText(markerText, (float)markerX, (float)markerY, SKTextAlign.Left, font, paint);
    }

    private string ToLowerRoman(int num) => ToUpperRoman(num).ToLowerInvariant();

    private string ToUpperRoman(int num)
    {
        if (num <= 0 || num > 3999)
            return num.ToString();

        var romanNumerals = new[] { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
        var values = new[] { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        var result = new System.Text.StringBuilder();

        for (var i = 0; i < values.Length; i++)
        {
            while (num >= values[i])
            {
                result.Append(romanNumerals[i]);
                num -= values[i];
            }
        }

        return result.ToString();
    }

    private string ToLowerAlpha(int num) => ToUpperAlpha(num).ToLowerInvariant();

    private string ToUpperAlpha(int num)
    {
        if (num <= 0)
            return "A";

        num--;
        var result = new System.Text.StringBuilder();

        while (num >= 0)
        {
            result.Insert(0, (char)('A' + (num % 26)));
            num = (num / 26) - 1;
        }

        return result.ToString();
    }

    private void DrawBorders(SKCanvas canvas, double offsetX, double offsetY, LayoutNode node)
    {
        var x = (float)(offsetX + node.PaddingLeft);
        var y = (float)(offsetY + node.PaddingTop);
        var width = (float)(node.ContentWidth);
        var height = (float)(node.ContentHeight);

        if (node.BorderLeftWidth > 0 && node.BorderLeftColor is not null)
        {
            using var paint = new SKPaint { Color = node.BorderLeftColor.ParseColorString(), StrokeWidth = (float)node.BorderLeftWidth, IsAntialias = true };
            canvas.DrawLine(x, y, x, y + height, paint);
        }

        if (node.BorderRightWidth > 0 && node.BorderRightColor is not null)
        {
            using var paint = new SKPaint { Color = node.BorderRightColor.ParseColorString(), StrokeWidth = (float)node.BorderRightWidth, IsAntialias = true };
            canvas.DrawLine(x + width, y, x + width, y + height, paint);
        }

        if (node.BorderTopWidth > 0 && node.BorderTopColor is not null)
        {
            using var paint = new SKPaint { Color = node.BorderTopColor.ParseColorString(), StrokeWidth = (float)node.BorderTopWidth, IsAntialias = true };
            canvas.DrawLine(x, y, x + width, y, paint);
        }

        if (node.BorderBottomWidth > 0 && node.BorderBottomColor is not null)
        {
            using var paint = new SKPaint { Color = node.BorderBottomColor.ParseColorString(), StrokeWidth = (float)node.BorderBottomWidth, IsAntialias = true };
            canvas.DrawLine(x, y + height, x + width, y + height, paint);
        }
    }
}
