using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Imapster.HtmlViewer.Rendering;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

public class BackgroundShorthandTests
{
    private readonly HtmlParser _htmlParser = new();

    [Fact]
    public void BackgroundShorthand_ColorSetsBackgroundColor()
    {
        // Marketing emails spell section fills as "background:#fff8e1"; the
        // background-color longhand alone never sees them.
        var htmlRoot = _htmlParser.Parse("<div style=\"background:#fff8e1;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.Equal("#fff8e1", style.BackgroundColor);
    }

    [Fact]
    public void BackgroundShorthand_ColorAmongOtherTokens()
    {
        // The colour token can appear next to unavailable values (url, repeat, position);
        // only the colour is applied.
        var htmlRoot = _htmlParser.Parse("<div style=\"background:#c0392b url(a.png) no-repeat center;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.Equal("#c0392b", style.BackgroundColor);
    }

    [Fact]
    public void BackgroundShorthand_ImageOnly_KeepsBackgroundColorUnset()
    {
        var htmlRoot = _htmlParser.Parse("<div style=\"background:url(a.png) no-repeat;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.Null(style.BackgroundColor);
    }

    [Fact]
    public void BackgroundShorthand_LaterBackgroundColorLonghandWins()
    {
        // Declarations apply in order, so the longhand after the shorthand wins.
        var htmlRoot = _htmlParser.Parse("<div style=\"background:#ff0000; background-color:#00ff00;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.Equal("#00ff00", style.BackgroundColor);
    }

    [Fact]
    public void BorderSegments_DrawnAtBorderBoxEdge()
    {
        // The probe case: a 4px border with 32px padding. The border sits at the
        // border-box edge, not hugging the content box, and each stroke is inset by
        // half its width so it stays inside the box.
        var node = new LayoutNode
        {
            Width = 1236,
            Height = 90,
            PaddingLeft = 32,
            PaddingTop = 32,
            ContentWidth = 1236 - 64 - 8,
            ContentHeight = 90 - 64 - 8,
            BorderTopWidth = 4,
            BorderRightWidth = 4,
            BorderBottomWidth = 4,
            BorderLeftWidth = 4,
            BorderTopColor = "#0000FF",
            BorderRightColor = "#0000FF",
            BorderBottomColor = "#0000FF",
            BorderLeftColor = "#0000FF",
        };

        var segments = Rendering.HtmlViewer.ComputeBorderSegments(0, 0, node);

        Assert.Equal(4, segments.Count);

        var top = Assert.Single(segments, s => s.Y1 == s.Y2 && s.Y1 == 2); // inset by half the 4px stroke
        Assert.Equal(0, top.X1);
        Assert.Equal(1236, top.X2);

        var bottom = Assert.Single(segments, s => s.Y1 == s.Y2 && s.Y1 == 88); // height - half the stroke
        Assert.Equal(0, bottom.X1);
        Assert.Equal(1236, bottom.X2);

        var left = Assert.Single(segments, s => s.X1 == s.X2 && s.X1 == 2);
        Assert.Equal(0, left.Y1);
        Assert.Equal(90, left.Y2);

        var right = Assert.Single(segments, s => s.X1 == s.X2 && s.X1 == 1234); // width - half the stroke
        Assert.Equal(0, right.Y1);
        Assert.Equal(90, right.Y2);
    }

    [Fact]
    public void BorderSegments_SidesWithoutWidthOrColorAreOmitted()
    {
        var node = new LayoutNode
        {
            Width = 100,
            Height = 50,
            BorderTopWidth = 0,
            BorderTopColor = "#0000FF",
            BorderLeftWidth = 2,
            BorderLeftColor = null,
        };

        Assert.Empty(Rendering.HtmlViewer.ComputeBorderSegments(0, 0, node));
    }
}