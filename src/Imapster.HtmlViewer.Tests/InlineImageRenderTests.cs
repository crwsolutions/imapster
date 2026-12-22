using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using SkiaSharp;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

// The class name clashes with the Imapster.HtmlViewer namespace; alias it.
using HtmlViewerControl = Imapster.HtmlViewer.Rendering.HtmlViewer;

/// <summary>
/// Render-level regression tests for inline images. These run the production draw
/// loop (DrawTextWithImages) on a real SKSurface with real layout output, which the
/// layout-only tests cannot do: the ZorgDomein hang was an infinite loop inside that
/// loop (the image branch never advanced its character index), so it could only be
/// caught by actually drawing. A regression here hangs the test run - the same
/// symptom the app showed.
/// </summary>
public class InlineImageRenderTests
{
    /// <summary>
    /// A line whose text is a single image object character must draw the image once
    /// and return x + imageWidth. Before the fix this never returned: the image was
    /// redrawn forever, the cursor advancing by the image width each iteration.
    /// </summary>
    [Fact]
    public void DrawTextWithImages_OnlyImage_Terminates_AndAdvancesByImageWidth()
    {
        var (line, map) = LayOutLine(@"<table><tr><td><img src=""https://example.com/logo.png"" alt=""Logo"" width=""150"" height=""49""/></td></tr></table>");

        using var surface = SKSurface.Create(new SKImageInfo(300, 100));
        using var font = new SKFont(SKTypeface.Default) { Size = 16 };
        using var paint = new SKPaint { IsAntialias = true };

        var result = HtmlViewerControl.DrawTextWithImages(surface.Canvas, font, line, map, line.Text, 10, 40, paint, 0);

        Assert.Equal(10 + 150, result, 0.01);

        // The placeholder box (fill #D9D9D9) must be visible at the drawn position
        // (x=10, bottom on the baseline 40, so the visible interior is well inside).
        using var reader = GetPixel(surface);
        var pixel = reader.At(75, 20);
        Assert.NotEqual(SKColors.White, pixel);
        Assert.InRange(pixel.Red, 200, 235);
        Assert.Equal(pixel.Red, pixel.Green);
        Assert.Equal(pixel.Red, pixel.Blue);
    }

    /// <summary>
    /// Text before and after the image on the same line: the result must advance by
    /// the first run's width + the image width + the last run's width, and all three
    /// parts must be drawn (text at the line start, gray placeholder box in the
    /// middle, text after it).
    /// </summary>
    [Fact]
    public void DrawTextWithImages_TextImageText_AdvancesByAllParts()
    {
        var (line, map) = LayOutLine(@"<table><tr><td>Before <img src=""https://example.com/logo.png"" alt=""Logo"" width=""150"" height=""49""/> after</td></tr></table>");

        using var font = new SKFont(SKTypeface.Default) { Size = 16 };
        var expected = font.MeasureText("Before ") + 150 + font.MeasureText(" after");

        using var surface = SKSurface.Create(new SKImageInfo(400, 100));
        using var paint = new SKPaint { IsAntialias = true };

        var result = HtmlViewerControl.DrawTextWithImages(surface.Canvas, font, line, map, line.Text, 0, 40, paint, 0);

        Assert.Equal(expected, result, 0.01);

        // The gray placeholder must be a sizeable area: the part of the 150x49 box
        // below the line top (the image grows upward, CSS-style, so the top is
        // clipped above the canvas).
        using var reader = GetPixel(surface);
        var grayCount = 0;
        for (var y = 0; y < 100; y++)
            for (var x = 0; x < 400; x++)
            {
                var p = reader.At(x, y);
                if (p.Red is > 200 and < 235 && p.Red == p.Green && p.Green == p.Blue)
                    grayCount++;
            }

        Assert.True(grayCount > 1000, $"Expected a sizeable part of the 150x49 placeholder box, found {grayCount} gray pixels");
    }

    /// <summary>
    /// An image wrapped in an anchor (a linked icon, as in the DEGIRO "Volg ons op" row)
    /// must still be mapped in the image map, so the renderer draws the bitmap instead of
    /// the object character. When the span's source node is the anchor rather than the
    /// image, the map misses the object character and the renderer draws it as text.
    /// </summary>
    [Fact]
    public void DrawTextWithImages_ImageInsideLink_IsMapped()
    {
        var html = @"<div><a href=""https://example.com""><img src=""data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg=="" alt=""X""/></a></div>";
        var (line, map) = LayOutLine(html);

        var ffPos = line.Text.IndexOf('\uFFFC');
        var spanDesc = string.Join("; ", line.StyleSpans.Select(s => $"[start={s.StartIndex},len={s.Length},src={s.SourceNode?.HtmlNode?.Type}]"));
        Assert.True(map.ContainsKey(ffPos),
            $"Image inside link NOT mapped. ffPos={ffPos}, mapKeys=[{string.Join(",", map.Keys)}], line.Text.Length={line.Text.Length}, spans={spanDesc}");
    }

    /// <summary>
    /// The DEGIRO "Volg ons op" row: five icons, each wrapped in an
    /// <c>&lt;a class="appleSocial"&gt;</c> link. Every icon's object character must be
    /// mapped to its image, so all five are drawn as bitmaps rather than object glyphs.
    /// Before the fix none of them mapped (the span's source is the anchor, not the
    /// image), so all five rendered as "OBJ" boxes.
    /// </summary>
    [Fact]
    public void DrawTextWithImages_LinkedIconRow_AllIconsMapped()
    {
        const string icon = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==";
        // Mirror the DEGIRO "Volg ons op" row: five icons, each an <a class="appleSocial">
        // (inline-block, width 37px) wrapping an <img>, all inside one table cell.
        var iconCell = "<a class=\"appleSocial\" href=\"https://x\" target=\"_blank\" style=\"text-align: center; width: 37px; display: inline-block\"><img alt=\"DEGIRO\" src=\"" + icon + "\"/></a>";
        var html = "<table><tr><td colspan=\"2\">" + iconCell + iconCell + iconCell + iconCell + iconCell + "</td></tr></table>";

        var engine = new LayoutEngine();
        var htmlRoot = new HtmlParser().Parse(html);
        var layoutRoot = engine.Layout(htmlRoot, 664);

        // Collect the line boxes of the leaf inline nodes (the <a> links that directly
        // wrap an <img>): those are the lines the renderer draws, as opposed to the
        // parent cell's combined line, which would double-count every icon.
        var iconNodes = new List<LayoutNode>();
        void Find(LayoutNode node)
        {
            if (node.LayoutType == LayoutType.Inline
                && node.Children.Any(c => c.HtmlNode?.Type == HtmlElementType.Image))
                iconNodes.Add(node);
            foreach (var child in node.Children)
                Find(child);
        }
        Find(layoutRoot);

        Assert.Equal(5, iconNodes.Count);

        var objectChars = 0;
        foreach (var iconNode in iconNodes)
        {
            var line = iconNode.LineBoxes.FirstOrDefault(lb => lb.Text.Contains('\uFFFC'));
            Assert.NotNull(line);
            var map = HtmlViewerControl.BuildLineImageMap(line!);
            Assert.NotNull(map);
            for (var pos = 0; pos < line!.Text.Length; pos++)
            {
                if (line.Text[pos] != '\uFFFC')
                    continue;
                objectChars++;
                Assert.True(map!.ContainsKey(pos),
                    $"Object character at line pos {pos} not mapped; map=[{string.Join(",", map.Keys)}], text='{line.Text.Replace("\uFFFC", "<img>")}'");
            }
        }

        Assert.Equal(5, objectChars);
    }

    /// <summary>
    /// Lays out the given HTML at 664px and returns the first line box containing an
    /// image object character with its image map, as the production renderer consumes
    /// them.
    /// </summary>
    private static (LineBox line, Dictionary<int, LineBox.InlineStyleSpan> map) LayOutLine(string html)
    {
        var engine = new LayoutEngine();
        engine.ImageProvider = null; // remote src: placeholder path, like the failing email
        var htmlRoot = new HtmlParser().Parse(html);
        var layoutRoot = engine.Layout(htmlRoot, 664);

        LineBox? line = null;
        void Find(LayoutNode node)
        {
            foreach (var lb in node.LineBoxes)
                if (lb.Text.Contains('\uFFFC'))
                    line = lb;
            foreach (var child in node.Children)
                Find(child);
        }
        Find(layoutRoot);
        Assert.NotNull(line);

        var map = HtmlViewerControl.BuildLineImageMap(line!);
        Assert.NotNull(map);

        return (line!, map!);
    }

    /// <summary>
    /// Reads pixels from the rendered surface (SkiaSharp 4.x: no SKImage.GetPixels).
    /// The reader is valid while the surface is alive; dispose it when done.
    /// </summary>
    private static PixelReader GetPixel(SKSurface surface)
    {
        var image = surface.Snapshot();
        var pixmap = new SKPixmap();
        if (!image.PeekPixels(pixmap))
        {
            image.Dispose();
            throw new InvalidOperationException("PeekPixels failed");
        }

        return new PixelReader(image, pixmap);
    }

    /// <summary>
    /// Holds the snapshot image and the pixmap over it, exposing pixel reads.
    /// </summary>
    private sealed class PixelReader : IDisposable
    {
        private readonly SKImage _image;
        private readonly SKPixmap _pixmap;

        public PixelReader(SKImage image, SKPixmap pixmap)
        {
            _image = image;
            _pixmap = pixmap;
        }

        public SKColor At(int x, int y) => _pixmap.GetPixelColor(x, y);

        public void Dispose()
        {
            _pixmap.Dispose();
            _image.Dispose();
        }
    }
}
