using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

public class FloatTests
{
    private readonly LayoutEngine _layoutEngine;
    private readonly HtmlParser _htmlParser;

    public FloatTests()
    {
        _layoutEngine = new LayoutEngine();
        _htmlParser = new HtmlParser();
    }

    private static IEnumerable<LayoutNode> Descendants(LayoutNode node)
    {
        foreach (var child in node.Children)
        {
            yield return child;
            foreach (var descendant in Descendants(child))
                yield return descendant;
        }
    }

    [Fact]
    public void Parse_FloatLeft_SetsCssFloatOnStyle()
    {
        var htmlRoot = _htmlParser.Parse("<table style=\"float:left\"><tr><td>x</td></tr></table>");

        var table = htmlRoot.Children.Single(c => c.Type == HtmlElementType.Table);
        Assert.Equal(CssFloat.Left, table.Style.Float);
    }

    [Fact]
    public void Parse_FloatRight_SetsCssFloatOnStyle()
    {
        var htmlRoot = _htmlParser.Parse("<div style=\"float:right\">x</div>");

        Assert.Equal(CssFloat.Right, htmlRoot.Children[0].Style.Float);
    }

    [Fact]
    public void Parse_FloatNoneByDefault()
    {
        var htmlRoot = _htmlParser.Parse("<div>x</div>");

        Assert.Equal(CssFloat.None, htmlRoot.Children[0].Style.Float);
    }

    [Fact]
    public void FloatedTable_ShrinksToContentWidth()
    {
        // The marketing-email CTA pattern: a bgcolor table with float:left inside a cell.
        var html = "<table><tr><td><table style=\"float:left\" bgcolor=\"#111111\">" +
                   "<tr><td>Shop heren</td></tr></table></td></tr></table>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 640);

        var floated = Descendants(layoutRoot).Single(n => n.Float == CssFloat.Left);
        Assert.True(floated.Width < 640, $"Floated table should shrink to its content width, was {floated.Width}");
        Assert.True(floated.Width > 0);
        // The table starts at the line start.
        Assert.Equal(0, floated.X);
    }

    [Fact]
    public void NonFloatedTable_StillFillsContainerWidth()
    {
        var html = "<table><tr><td><table bgcolor=\"#111111\"><tr><td>Shop heren</td></tr></table></td></tr></table>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 640);

        var tables = Descendants(layoutRoot).Where(n => n.HtmlNode?.Type == HtmlElementType.Table).ToList();
        var inner = tables.Last();
        Assert.Equal(CssFloat.None, inner.Float);
        Assert.Equal(640, inner.Width);
    }

    [Fact]
    public void FloatedTable_WithExplicitWidth_KeepsThatWidth()
    {
        var html = "<table><tr><td><table style=\"float:left;width:300px\"><tr><td>Shop heren</td></tr></table></td></tr></table>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 640);

        var floated = Descendants(layoutRoot).Single(n => n.Float == CssFloat.Left);
        Assert.Equal(300, floated.Width);
    }

    [Fact]
    public void FloatRightBlock_SitsAtLineEnd()
    {
        var html = "<div style=\"float:right\">Box</div>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 640);

        var floated = layoutRoot.Children[0];
        Assert.Equal(CssFloat.Right, floated.Float);
        // The right float ends at the container's right edge.
        Assert.True(floated.X + floated.Width <= 640, $"Right float overflows: x={floated.X}, width={floated.Width}");
        Assert.True(floated.X > 0, $"Right float should sit at the line end, was x={floated.X}");
    }

    [Fact]
    public void FloatDoesNotInherit()
    {
        var htmlRoot = _htmlParser.Parse("<div style=\"float:left\"><p>Text</p></div>");

        var paragraph = htmlRoot.Children[0].Children[0];
        Assert.Equal(CssFloat.None, paragraph.Style.Float);
    }
}