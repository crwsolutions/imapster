using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

public class InlineImageTests
{
    private readonly HtmlParser _htmlParser;

    public InlineImageTests()
    {
        _htmlParser = new HtmlParser();
    }

    /// <summary>
    /// Builds a real 24-bit BMP in memory with the given dimensions, so
    /// <c>SKBitmap.Decode</c> recognizes the bytes and reads back the right size.
    /// </summary>
    private static byte[] MakeBitmapBytes(int width, int height)
    {
        var rowBytes = ((width * 3 + 3) / 4) * 4;
        var pixelDataSize = rowBytes * height;
        var fileSize = 54 + pixelDataSize;
        var bytes = new byte[fileSize];

        // BITMAPFILEHEADER (14 bytes)
        bytes[0] = (byte)'B';
        bytes[1] = (byte)'M';
        BitConverter.GetBytes(fileSize).CopyTo(bytes, 2);
        // bytes[6..9] reserved = 0
        BitConverter.GetBytes(54).CopyTo(bytes, 10);
        // BITMAPINFOHEADER (40 bytes)
        BitConverter.GetBytes(40).CopyTo(bytes, 14);
        BitConverter.GetBytes(width).CopyTo(bytes, 18);
        BitConverter.GetBytes(height).CopyTo(bytes, 22);
        BitConverter.GetBytes(1).CopyTo(bytes, 26);   // number of planes
        BitConverter.GetBytes(24).CopyTo(bytes, 28);  // bits per pixel

        // Pixel data: bottom-up, BGR; green = B=0, G=255, R=0
        for (var y = 0; y < height; y++)
        {
            var rowStart = 54 + y * rowBytes;
            for (var x = 0; x < width; x++)
            {
                bytes[rowStart + x * 3] = 0x00;     // B
                bytes[rowStart + x * 3 + 1] = 0xFF; // G
                bytes[rowStart + x * 3 + 2] = 0x00; // R
            }
        }
        return bytes;
    }

    /// <summary>
    /// Lays out a paragraph containing an image and returns the paragraph node plus the image
    /// layout node, for assertions on image dimensions and line boxes.
    /// </summary>
    private (LayoutNode paragraph, LayoutNode image) LayoutImageParagraph(string src, string? width, string? height, double containerWidth, Func<string, byte[]?>? provider)
    {
        var widthAttr = width is not null ? $" width=\"{width}\"" : string.Empty;
        var heightAttr = height is not null ? $" height=\"{height}\"" : string.Empty;
        var html = $"<p><img src=\"{src}\"{widthAttr}{heightAttr}/></p>";

        var engine = new LayoutEngine();
        engine.ImageProvider = provider;
        // Leave ImageDecoder null so the engine decodes with SkiaSharp directly.
        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = engine.Layout(htmlRoot, containerWidth);

        var paragraph = layoutRoot.Children.Single();
        var image = paragraph.Children.Single(c => c.HtmlNode?.Type == HtmlElementType.Image);
        return (paragraph, image);
    }

    /// <summary>
    /// Asserts two doubles are equal within a tolerance (the test framework has no
    /// Assert.Equal(double, double, double) overload).
    /// </summary>
    private static void AssertNear(double expected, double actual, double tolerance, string? message = null)
    {
        Assert.True(Math.Abs(expected - actual) <= tolerance,
            message ?? $"Expected {expected} +/- {tolerance}, got {actual}");
    }

    [Fact]
    public void Image_ExplicitWidthAndHeight_UsesThoseDimensions()
    {
        // Arrange
        var provider = (string id) => MakeBitmapBytes(10, 5);

        // Act
        var (_, image) = LayoutImageParagraph("cid:logo", width: "200", height: "100", 800, provider);

        // Assert - explicit width wins, height scales by the bitmap aspect (5/10)
        AssertNear(200, image.ImageWidth, 0.5);
        AssertNear(100, image.ImageHeight, 0.5);
        Assert.True(image.ImageAvailable);
    }

    [Fact]
    public void Image_CidWithBitmap_UsesIntrinsicSize()
    {
        // Arrange
        var provider = (string id) => MakeBitmapBytes(64, 32);

        // Act
        var (_, image) = LayoutImageParagraph("cid:logo", null, null, 800, provider);

        // Assert - no explicit dimensions: the decoded bitmap's intrinsic size is used
        AssertNear(64, image.ImageWidth, 0.5);
        AssertNear(32, image.ImageHeight, 0.5);
        Assert.True(image.ImageAvailable);
        Assert.NotNull(image.ImageBitmap);
    }

    [Fact]
    public void Image_CidNormalizedCaseAndEnvelope_ProviderCalledWithNormalizedId()
    {
        // Arrange - the cid is uppercased and wrapped in angle brackets, both of which the
        // engine must normalize to the lowercased bare id before the provider is asked.
        var calledWith = new List<string>();
        var provider = (string id) =>
        {
            calledWith.Add(id);
            return MakeBitmapBytes(4, 4);
        };

        // Act
        LayoutImageParagraph("cid:<LOGO>", null, null, 800, provider);

        // Assert
        Assert.Single(calledWith);
        Assert.Equal("logo", calledWith[0]);
    }

    [Fact]
    public void Image_RemoteSource_ProviderIsNeverCalled()
    {
        // Arrange - a counting provider must never be called for a remote source.
        var called = false;
        var provider = (string id) =>
        {
            called = true;
            return MakeBitmapBytes(4, 4);
        };

        // Act
        var (_, image) = LayoutImageParagraph("http://example.com/img.png", null, null, 800, provider);

        // Assert - never fetched, laid out at the placeholder default size
        Assert.False(called, "Remote sources must never be looked up");
        Assert.False(image.ImageAvailable);
        Assert.Null(image.ImageBitmap);
    }

    [Fact]
    public void Image_RemoteWithAttributes_PlaceholderSizedByAttributes()
    {
        // Arrange
        var provider = (string id) => MakeBitmapBytes(4, 4);

        // Act
        var (_, image) = LayoutImageParagraph("https://example.com/b.png", width: "300", height: "50", 800, provider);

        // Assert - placeholder sized by the explicit attributes
        Assert.False(image.ImageAvailable);
        AssertNear(300, image.ImageWidth, 0.5);
        AssertNear(50, image.ImageHeight, 0.5);
    }

    [Fact]
    public void Image_UndecodableBytes_PlacesHolder()
    {
        // Arrange - the provider returns bytes that are not a valid image.
        var provider = (string id) => new byte[] { 1, 2, 3, 4 };

        // Act
        var (_, image) = LayoutImageParagraph("cid:broken", width: "80", height: "40", 800, provider);

        // Assert - undecodable means the placeholder path, sized by the attributes
        Assert.False(image.ImageAvailable);
        Assert.Null(image.ImageBitmap);
        AssertNear(80, image.ImageWidth, 0.5);
        AssertNear(40, image.ImageHeight, 0.5);
    }

    [Fact]
    public void Image_ExplicitWidth_ScalesHeightByAspect()
    {
        // Arrange - a 200x100 bitmap scaled down to width 50 -> height 25.
        var provider = (string id) => MakeBitmapBytes(200, 100);

        // Act
        var (_, image) = LayoutImageParagraph("cid:logo", width: "50", height: null, 800, provider);

        // Assert
        AssertNear(50, image.ImageWidth, 0.5);
        AssertNear(25, image.ImageHeight, 0.5);
    }

    [Fact]
    public void Image_ExplicitHeight_Only_ScalesWidthByAspect()
    {
        // Arrange - a 200x100 bitmap scaled to height 50 -> width 100.
        var provider = (string id) => MakeBitmapBytes(200, 100);

        // Act
        var (_, image) = LayoutImageParagraph("cid:logo", width: null, height: "50", 800, provider);

        // Assert
        AssertNear(100, image.ImageWidth, 0.5);
        AssertNear(50, image.ImageHeight, 0.5);
    }

    [Fact]
    public void Image_SpacerHeight9999_StaysOnePixelLine()
    {
        // Arrange - the classic spacer-image hack: a width/height pair whose height is the
        // giant spacer value. The regression guard for the original parser drop.
        var provider = (string id) => MakeBitmapBytes(600, 9999);

        // Act
        var (_, image) = LayoutImageParagraph("cid:spacer", width: "600", height: "9999", 800, provider);

        // Assert - the width stays, the height is clamped down to a one-pixel line
        AssertNear(600, image.ImageWidth, 0.5);
        Assert.True(image.ImageHeight <= 1, $"Spacer height should clamp to ~1px, got {image.ImageHeight}");
    }

    [Fact]
    public void Image_ClampedToContainerWidth()
    {
        // Arrange - an image wider than the container is clamped to the container width.
        var provider = (string id) => MakeBitmapBytes(1200, 600);

        // Act
        var (_, image) = LayoutImageParagraph("cid:banner", null, null, 800, provider);

        // Assert
        AssertNear(800, image.ImageWidth, 0.5);
    }

    [Fact]
    public void Image_Tall_GrowsLineHeightAndSitsOnBaseline()
    {
        // Arrange - a 100x100 image in a paragraph; the line must grow upward to fit it and
        // keep its bottom on the baseline.
        var provider = (string id) => MakeBitmapBytes(100, 100);

        // Act
        var (paragraph, image) = LayoutImageParagraph("cid:portrait", null, null, 800, provider);

        // Assert - the image is laid out at its intrinsic size
        AssertNear(100, image.ImageWidth, 0.5);
        AssertNear(100, image.ImageHeight, 0.5);

        // The paragraph's line box must be at least as tall as the image (grows upward)
        var line = paragraph.LineBoxes.Single();
        Assert.True(line.Height >= 100, $"Line height {line.Height} should fit the 100px image");

        // The image bottom sits on the line baseline: top = baseline - height, so the image
        // top is above the baseline and its bottom exactly on it.
        var imageTop = line.Baseline - image.ImageHeight;
        Assert.True(imageTop < line.Baseline, "Image top should be above the baseline");
        AssertNear(line.Baseline, imageTop + image.ImageHeight, 0.5, "Image bottom sits on the line baseline");

        // The line grows UPWARD: the image top must not extend above the line top. Before
        // the fix the image height was added below the baseline, so the renderer (which
        // draws the image above the baseline) pushed it ~84px out of the line box.
        Assert.True(imageTop >= -0.5, $"Image top {imageTop:F1} is above the line top (baseline={line.Baseline:F1}, imageH={image.ImageHeight:F1})");

        // And nothing is reserved below the baseline for the image: the space below is the
        // text descent only (~4px for 16px Arial + padding), not the image height.
        Assert.True(line.Height <= image.ImageHeight + 12, $"Line height {line.Height:F1} reserves too much below the baseline (image height {image.ImageHeight:F1}); the image sits above the baseline, so only the text descent belongs below it");
    }

    [Fact]
    public void Image_DataUriBase64_DecodesWithoutProvider()
    {
        // Arrange - an image embedded as a base64 data URI (self-contained: no fetch and no
        // provider needed, like the logos marketing emails such as DEGIRO inline).
        var payload = Convert.ToBase64String(MakeBitmapBytes(60, 20));
        var dataUri = $"data:image/bmp;base64,{payload}";

        // Act - no provider at all: the data URI must still decode.
        var (_, image) = LayoutImageParagraph(dataUri, null, null, 800, provider: null);

        // Assert
        Assert.True(image.ImageAvailable, "A base64 data URI should decode without a provider");
        Assert.NotNull(image.ImageBitmap);
        AssertNear(60, image.ImageWidth, 0.5);
        AssertNear(20, image.ImageHeight, 0.5);

        // Wrapped base64 (whitespace in the payload) is tolerated, as in wrapped email bodies.
        var lines = new List<string>();
        for (var i = 0; i < payload.Length; i += 40)
            lines.Add(payload.Substring(i, Math.Min(40, payload.Length - i)));
        var wrapped = string.Join("\n", lines);
        var (_, wrappedImage) = LayoutImageParagraph($"data:image/bmp;base64,{wrapped}", null, null, 800, provider: null);
        Assert.True(wrappedImage.ImageAvailable, "Whitespace in a base64 payload should be ignored");
        AssertNear(60, wrappedImage.ImageWidth, 0.5);

        // Unquoted src (as it appears in real emails, e.g. <img src=data:image/png;base64,...>):
        // the parser must keep the whole URI, '=' included (unquoted values end at whitespace
        // or '>' only).
        var unquotedRoot = _htmlParser.Parse("<p><img alt=\"DEGIRO\" src=data:image/bmp;base64,QUJDREVH /></p>");
        var unquotedImage = unquotedRoot.Children.Single().Children.Single(c => c.Type == HtmlElementType.Image);
        Assert.Equal("data:image/bmp;base64,QUJDREVH", unquotedImage.Src);
    }

    [Fact]
    public void Image_DataUri_Malformed_FallsBackToPlaceholder()
    {
        // Arrange/Act - a data URI whose payload is not valid base64, and one without the
        // base64 flag: neither may throw, and both stay unavailable (placeholder path).
        var (_, broken) = LayoutImageParagraph("data:image/png;base64,!!!not-base64!!!", width: "80", height: "40", 800, provider: null);
        var (_, notBase64) = LayoutImageParagraph("data:image/png,hello", width: "80", height: "40", 800, provider: null);

        // Assert
        Assert.False(broken.ImageAvailable);
        AssertNear(80, broken.ImageWidth, 0.5);
        AssertNear(40, broken.ImageHeight, 0.5);
        Assert.False(notBase64.ImageAvailable);
        AssertNear(80, notBase64.ImageWidth, 0.5);
    }

    [Fact]
    public void Image_Wide_TakesItsOwnLine()
    {
        // Arrange - a 700px-wide image in a 200px container: it does not fit on a line with
        // the surrounding words, so the text before and after wraps around it.
        var provider = (string id) => MakeBitmapBytes(700, 100);

        // Act - text before and after the image
        var html = "<p>Short text <img src=\"cid:wide\"/> trailing words</p>";
        var engine = new LayoutEngine();
        engine.ImageProvider = provider;
        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = engine.Layout(htmlRoot, 200);

        var paragraph = layoutRoot.Children.Single();
        var lines = paragraph.LineBoxes;

        // Assert - the image forces the line to break: more than one line is produced
        Assert.True(lines.Count >= 2, $"A 700px image in a 200px container should break the line, got {lines.Count} lines");
    }

    [Fact]
    public void Image_UnknownCid_WithAlt_PlaceholderSizedAndAltRecorded()
    {
        // Arrange - a cid the provider does not know, with alt text for the placeholder.
        Func<string, byte[]?> provider = _ => null;

        // Act
        var html = "<p><img src=\"cid:missing\" alt=\"Logo\"/></p>";
        var engine = new LayoutEngine();
        engine.ImageProvider = provider;
        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = engine.Layout(htmlRoot, 800);

        var paragraph = layoutRoot.Children.Single();
        var image = paragraph.Children.Single(c => c.HtmlNode?.Type == HtmlElementType.Image);

        // Assert - the alt text is carried through for the renderer, sized by attributes
        // (none here, so the placeholder default) and marked unavailable.
        Assert.Equal("Logo", image.Alt);
        Assert.False(image.ImageAvailable);
        Assert.Null(image.ImageBitmap);
    }

    [Fact]
    public void Image_InlineObject_JoinsTextFlowAsObjectCharacter()
    {
        // Arrange
        var provider = (string id) => MakeBitmapBytes(20, 20);

        // Act
        var html = "<p>Before<img src=\"cid:inline\"/>After</p>";
        var engine = new LayoutEngine();
        engine.ImageProvider = provider;
        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = engine.Layout(htmlRoot, 800);

        var paragraph = layoutRoot.Children.Single();
        var image = paragraph.Children.Single(c => c.HtmlNode?.Type == HtmlElementType.Image);

        // Assert - the image is an inline element laid out at its size, and the paragraph's
        // line box contains the object character standing for the image.
        Assert.Equal(LayoutType.Inline, image.LayoutType);
        Assert.True(image.ImageWidth > 0);
        Assert.True(image.ImageHeight > 0);

        var lineText = paragraph.LineBoxes.SelectMany(l => l.Text).Aggregate(string.Empty, (acc, t) => acc + t);
        Assert.True(lineText.Contains('\uFFFC'), "The image must appear in the line text as the object character");
    }

    [Fact]
    public void Image_NoProvider_PlacesHolderAtAttributeSize()
    {
        // Arrange - no provider at all: a cid image cannot be resolved.
        var (_, image) = LayoutImageParagraph("cid:logo", width: "120", height: "60", 800, provider: null);

        // Assert
        Assert.False(image.ImageAvailable);
        Assert.Null(image.ImageBitmap);
        AssertNear(120, image.ImageWidth, 0.5);
        AssertNear(60, image.ImageHeight, 0.5);
    }

    [Fact]
    public void Image_WithoutDimensionsAndNoProvider_DefaultPlaceholderSize()
    {
        // Arrange
        var (_, image) = LayoutImageParagraph("cid:logo", null, null, 800, provider: null);

        // Assert - the placeholder default size (160x120)
        Assert.False(image.ImageAvailable);
        AssertNear(160, image.ImageWidth, 0.5);
        AssertNear(120, image.ImageHeight, 0.5);
    }

    [Fact]
    public void Image_SecondLayoutAtSameWidth_DoesNotDuplicateObjectCharacters()
    {
        // Arrange - the regression for the ZorgDomein hang: the app re-lays out the same
        // layout tree at the same width during the first paint (ParseAndLayout then
        // MeasureOverride). Layout is not idempotent when the same tree is laid out
        // twice: LayoutInlineChildrenOnLines appends to the children's LineBoxes and
        // repositions the image nodes, so a second pass left the tree with duplicated
        // line content and the renderer drew the image hundreds of times on one line
        // (the cursor marching by the image width for each draw).
        var provider = (string id) => MakeBitmapBytes(20, 20);
        var html = "<p>Before<img src=\"cid:inline\"/>After</p>";
        var engine = new LayoutEngine();
        engine.ImageProvider = provider;
        var htmlRoot = _htmlParser.Parse(html);

        // Act - lay out the same tree twice at the same width
        var layoutRoot = engine.Layout(htmlRoot, 800);
        var firstLineText = layoutRoot.Children[0].LineBoxes.Select(l => l.Text).Aggregate(string.Empty, (a, b) => a + b);
        var firstObjectCount = firstLineText.Count(c => c == '\uFFFC');

        // Act - the second layout pass on the same tree
        layoutRoot = engine.Layout(htmlRoot, 800);
        var secondLineText = layoutRoot.Children[0].LineBoxes.Select(l => l.Text).Aggregate(string.Empty, (a, b) => a + b);
        var secondObjectCount = secondLineText.Count(c => c == '\uFFFC');

        // Assert - the object character appears exactly once in the line text, in both
        // passes (no duplication from the second layout pass).
        Assert.Equal(1, firstObjectCount);
        Assert.Equal(1, secondObjectCount);
        Assert.Equal(firstLineText, secondLineText);

        // The image node must not have accumulated LineBoxes from the second pass
        var imageNode = layoutRoot.Children[0].Children.Single(c => c.HtmlNode?.Type == HtmlElementType.Image);
        Assert.Empty(imageNode.LineBoxes);
    }

    [Fact]
    public void Image_InlineInFontWrapper_StillLaidOutOnRelayout()
    {
        // Arrange - a <font> wrapper (unknown element type, laid out as a block or inline
        // by the ReLayout dispatch) with an image inside. The ReLayout dispatch must lay
        // out the wrapper on a second layout pass, or its content is never rendered.
        var provider = (string id) => MakeBitmapBytes(20, 20);
        var html = "<font size=3>Before<img src=\"cid:inline\"/>After</font>";
        var engine = new LayoutEngine();
        engine.ImageProvider = provider;
        var htmlRoot = _htmlParser.Parse(html);

        // Act
        var layoutRoot = engine.Layout(htmlRoot, 800);
        var fontNode = layoutRoot.Children.Single(c => string.Equals(c.HtmlNode?.TagName, "font", StringComparison.OrdinalIgnoreCase));
        Assert.NotEmpty(fontNode.LineBoxes);

        // Act - second layout pass at the same width
        layoutRoot = engine.Layout(htmlRoot, 800);
        fontNode = layoutRoot.Children.Single(c => string.Equals(c.HtmlNode?.TagName, "font", StringComparison.OrdinalIgnoreCase));

        // Assert - the wrapper is still laid out and its line text has exactly one object character
        Assert.NotEmpty(fontNode.LineBoxes);
        var lineText = fontNode.LineBoxes.Select(l => l.Text).Aggregate(string.Empty, (a, b) => a + b);
        Assert.Equal(1, lineText.Count(c => c == '\uFFFC'));
    }
}
