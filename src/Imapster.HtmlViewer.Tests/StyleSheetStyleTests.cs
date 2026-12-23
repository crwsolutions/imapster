using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Tests for class-based styling from <c>&lt;style&gt;</c> blocks: element/class/id/compound
/// selectors and the descendant combinator apply through the shared property applier, with
/// specificity and source order breaking ties, and the inline style attribute always winning.
/// </summary>
public class StyleSheetStyleTests
{
    private readonly HtmlParser _htmlParser = new();

    private static HtmlNode FindByTag(HtmlNode root, string tagName)
    {
        foreach (var node in Flatten(root))
        {
            if (string.Equals(node.TagName, tagName, StringComparison.OrdinalIgnoreCase))
                return node;
        }
        throw new InvalidOperationException($"No <{tagName}> element found.");
    }

    private static IEnumerable<HtmlNode> Flatten(HtmlNode node)
    {
        yield return node;
        foreach (var child in node.Children)
            foreach (var descendant in Flatten(child))
                yield return descendant;
    }

    private static bool IsTag(HtmlNode node, string tagName) =>
        string.Equals(node.TagName, tagName, StringComparison.OrdinalIgnoreCase);

    [Fact]
    public void Parse_ClassRule_StylesFontSizeAndColor()
    {
        var html = "<style>.big{font-size:24px;color:#FF0000}</style><div class=\"big\">Text</div>";

        var div = FindByTag(_htmlParser.Parse(html), "div");

        Assert.Equal(24, div.Style.FontSize);
        Assert.Equal("#FF0000", div.Style.Color);
    }

    [Fact]
    public void Parse_IdRule_StylesColor()
    {
        var html = "<style>#main{color:#0000FF}</style><div id=\"main\">Text</div>";

        var div = FindByTag(_htmlParser.Parse(html), "div");

        Assert.Equal("#0000FF", div.Style.Color);
    }

    [Fact]
    public void Parse_InlineStyle_OverridesClassRule()
    {
        var html = "<style>.x{color:#FF0000;font-size:24px}</style>"
                 + "<div class=\"x\" style=\"color:#00FF00\">Text</div>";

        var div = FindByTag(_htmlParser.Parse(html), "div");

        // Inline wins for the property it sets; the class rule still supplies the rest.
        Assert.Equal("#00FF00", div.Style.Color);
        Assert.Equal(24, div.Style.FontSize);
    }

    [Fact]
    public void Parse_InlineStyle_WinsOverImportantInStylesheet()
    {
        var html = "<style>.x{color:#FF0000 !important}</style>"
                 + "<div class=\"x\" style=\"color:#00FF00\">Text</div>";

        var div = FindByTag(_htmlParser.Parse(html), "div");

        Assert.Equal("#00FF00", div.Style.Color);
    }

    [Fact]
    public void Parse_ClassRuleBeatsTagRule_Specificity()
    {
        var html = "<style>p{color:#FF0000}.x{color:#00FF00}</style><p class=\"x\">Text</p>";

        var p = FindByTag(_htmlParser.Parse(html), "p");

        // Class specificity (10) beats tag specificity (1).
        Assert.Equal("#00FF00", p.Style.Color);
    }

    [Fact]
    public void Parse_LaterRuleWins_AtEqualSpecificity()
    {
        var html = "<style>.x{color:#FF0000}.x{color:#00FF00}</style><div class=\"x\">Text</div>";

        var div = FindByTag(_htmlParser.Parse(html), "div");

        Assert.Equal("#00FF00", div.Style.Color);
    }

    [Fact]
    public void Parse_DescendantSelector_AppliesToNestedElement()
    {
        var html = "<style>td .cta{color:#FF0000}</style>"
                 + "<table><tr><td><span class=\"cta\">In cell</span></td>"
                 + "<td><span class=\"cta\">Also in cell</span></td></tr></table>"
                 + "<span class=\"cta\">Not in cell</span>";

        var root = _htmlParser.Parse(html);
        var spans = Flatten(root).Where(n => IsTag(n, "span")).ToList();

        Assert.Equal(3, spans.Count);
        Assert.Equal("#FF0000", spans[0].Style.Color);
        Assert.Equal("#FF0000", spans[1].Style.Color);
        Assert.Null(spans[2].Style.Color); // no td ancestor: rule does not apply
    }

    [Fact]
    public void Parse_CompoundSelector_AppliesToMatchingElement()
    {
        var html = "<style>td.cta{color:#FF0000}</style>"
                 + "<table><tr><td class=\"cta\">Cell</td><td>Plain</td></tr></table>";

        var root = _htmlParser.Parse(html);
        var cells = Flatten(root).Where(n => IsTag(n, "td")).ToList();

        Assert.Equal(2, cells.Count);
        Assert.Equal("#FF0000", cells[0].Style.Color);
        Assert.Null(cells[1].Style.Color);
    }

    [Fact]
    public void Parse_PseudoClass_IsStripped()
    {
        var html = "<style>a:hover{color:#FF0000}</style><a href=\"#\">Link</a>";

        var a = FindByTag(_htmlParser.Parse(html), "a");

        Assert.Equal("#FF0000", a.Style.Color);
    }

    [Fact]
    public void Parse_UniversalRule_AppliesToElement()
    {
        var html = "<style>*{color:#0000FF}</style><p>Text</p>";

        var p = FindByTag(_htmlParser.Parse(html), "p");

        Assert.Equal("#0000FF", p.Style.Color);
    }

    [Fact]
    public void Parse_StyleRule_AppliesBoxAndTextProperties()
    {
        var html = "<style>.box{padding:10px;border:1px solid #CCCCCC;text-align:center}</style>"
                 + "<div class=\"box\">Text</div>";

        var div = FindByTag(_htmlParser.Parse(html), "div");

        Assert.True(div.Style.PaddingTopSet);
        Assert.Equal(10, div.Style.PaddingTop);
        Assert.Equal(10, div.Style.PaddingLeft);
        Assert.True(div.Style.BorderTopWidthSet);
        Assert.Equal(1, div.Style.BorderTopWidth);
        Assert.Equal("#CCCCCC", div.Style.BorderTopColor);
        Assert.Equal(Imapster.HtmlViewer.Parsing.TextAlignment.Center, div.Style.TextAlign);
    }

    [Fact]
    public void Parse_StyleSheetRule_SupportsDisplayNoneOnCompound()
    {
        var html = "<style>span.hide{display:none}</style><span class=\"hide\">Gone</span><span>Here</span>";

        var root = _htmlParser.Parse(html);
        var text = string.Concat(Flatten(root).Select(n => n.TextContent));

        Assert.DoesNotContain("Gone", text);
        Assert.Contains("Here", text);
    }

    [Fact]
    public void Parse_AttributeSelector_RuleIsIgnored()
    {
        var html = "<style>input[type=text]{display:none}</style><input type=\"text\"/><b>Here</b>";

        var root = _htmlParser.Parse(html);

        Assert.Contains(Flatten(root), n => IsTag(n, "input"));
    }
}