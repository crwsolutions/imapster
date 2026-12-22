using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

public class BorderShorthandTests
{
    private readonly LayoutEngine _layoutEngine;
    private readonly HtmlParser _htmlParser;

    public BorderShorthandTests()
    {
        _layoutEngine = new LayoutEngine();
        _htmlParser = new HtmlParser();
    }

    [Fact]
    public void BorderTopShorthand_SetsWidthAndColor()
    {
        var htmlRoot = _htmlParser.Parse("<div style=\"border-top: 1px solid #C6C6C6;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.True(style.BorderTopWidthSet);
        Assert.Equal(1, style.BorderTopWidth);
        Assert.Equal("#C6C6C6", style.BorderTopColor);
    }

    [Fact]
    public void BorderBottomShorthand_ColorBeforeWidth()
    {
        // Token order is free in CSS: "#fff 0px solid" must work like "0px solid #fff".
        var htmlRoot = _htmlParser.Parse("<div style=\"border-bottom: #ffffff 0px solid;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.True(style.BorderBottomWidthSet);
        Assert.Equal(0, style.BorderBottomWidth);
        Assert.Equal("#ffffff", style.BorderBottomColor);
    }

    [Fact]
    public void BorderNone_SetsWidthZero()
    {
        var htmlRoot = _htmlParser.Parse("<div style=\"border-top: none;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.True(style.BorderTopWidthSet);
        Assert.Equal(0, style.BorderTopWidth);
    }

    [Fact]
    public void BorderShorthand_AllSides()
    {
        var htmlRoot = _htmlParser.Parse("<div style=\"border: 2px solid red;\"><p>x</p></div>");

        var style = htmlRoot.Children[0].Style;
        Assert.Equal(2, style.BorderTopWidth);
        Assert.Equal(2, style.BorderRightWidth);
        Assert.Equal(2, style.BorderBottomWidth);
        Assert.Equal(2, style.BorderLeftWidth);
        Assert.Equal("#FF0000", style.BorderTopColor);
        Assert.Equal("#FF0000", style.BorderLeftColor);
    }

    [Fact]
    public void CenteredBlock_TextLinesAreCentered()
    {
        var html = "<div style=\"text-align:center\">Hello</div>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 640);

        var div = layoutRoot.Children[0];
        var line = Assert.Single(div.LineBoxes);
        // The line is centered: its X offset accounts for the line width inside the container.
        Assert.True(line.X > 0, $"Centered line should have a positive X, was {line.X}");
        Assert.True(line.X < 640 / 2, $"Centered line X out of range: {line.X}");
    }

    [Fact]
    public void CenteredCell_ImageIsCentered()
    {
        // The header logo pattern: an image (with explicit dimensions) in an align="center"
        // cell renders centered instead of at the line start.
        var html = "<table><tr><td align=\"center\"><img width=\"38\" height=\"24\" src=\"x.png\" alt=\"Logo\"></td></tr></table>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 640);

        LayoutNode? image = null;
        void Find(LayoutNode node)
        {
            if (node.HtmlNode?.Type == HtmlElementType.Image)
                image = node;
            foreach (var child in node.Children)
                Find(child);
        }
        Find(layoutRoot);

        Assert.NotNull(image);
        // Centered in the cell (640 wide): the image (38px) sits near the middle, not at 0.
        Assert.True(image!.X > 100, $"Centered image should be near the middle, was x={image.X}");
    }

    [Fact]
    public void LeftAlignedBlock_Unchanged()
    {
        var html = "<div>Plain text</div>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 640);

        var div = layoutRoot.Children[0];
        var line = Assert.Single(div.LineBoxes);
        Assert.Equal(0, line.X);
    }
}