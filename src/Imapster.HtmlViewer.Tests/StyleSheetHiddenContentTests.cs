using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Tests for <c>&lt;style&gt;</c> blocks: rules that hide content (display:none on tag,
/// class or universal selectors, including inside @media queries) must remove the element
/// from the parse tree, the same way an inline display:none does.
/// </summary>
public class StyleSheetHiddenContentTests
{
    private readonly HtmlParser _htmlParser = new();

    private static string AllText(HtmlNode root) =>
        string.Concat(Flatten(root).Select(n => n.TextContent));

    private static IEnumerable<HtmlNode> Flatten(HtmlNode node)
    {
        yield return node;
        foreach (var child in node.Children)
            foreach (var descendant in Flatten(child))
                yield return descendant;
    }

    [Fact]
    public void Parse_ClassRuleWithDisplayNone_RemovesElement()
    {
        var html = "<style>.hide{display:none}</style>"
                 + "<div class=\"hide\">Hidden CTA</div>"
                 + "<p>Visible content</p>";

        var root = _htmlParser.Parse(html);
        var text = AllText(root);

        Assert.DoesNotContain("Hidden CTA", text);
        Assert.Contains("Visible content", text);
    }

    [Fact]
    public void Parse_TagRuleWithDisplayNone_RemovesElement()
    {
        var html = "<style>span{display:none}</style>"
                 + "<span>Hidden</span>"
                 + "<b>Visible</b>";

        var root = _htmlParser.Parse(html);
        var text = AllText(root);

        Assert.DoesNotContain("Hidden", text);
        Assert.Contains("Visible", text);
    }

    [Fact]
    public void Parse_ClassRuleWithDisplayNoneImportant_RemovesElement()
    {
        var html = "<style>.mobile-hide{display:none !important}</style>"
                 + "<div class=\"mobile-hide\">Hidden</div><p>Visible</p>";

        var root = _htmlParser.Parse(html);

        Assert.DoesNotContain("Hidden", AllText(root));
        Assert.Contains("Visible", AllText(root));
    }

    [Fact]
    public void Parse_MediaMaxWidth480_HidesAt480_ShowsAt800()
    {
        var html = "<style>@media only screen and (max-width:480px){ .mobile-hide{ display:none !important } }</style>"
                 + "<div class=\"mobile-hide\">CTA for mobile</div>"
                 + "<p>Always visible</p>";

        var hiddenAt480 = _htmlParser.Parse(html, 480);
        Assert.DoesNotContain("CTA for mobile", AllText(hiddenAt480));
        Assert.Contains("Always visible", AllText(hiddenAt480));

        var shownAt800 = _htmlParser.Parse(html, 800);
        Assert.Contains("CTA for mobile", AllText(shownAt800));
    }

    [Fact]
    public void Parse_MediaMinWidth_HidesOnlyWhenConditionMet()
    {
        var html = "<style>@media screen and (min-width: 600px){ .wide-only{ display:none } }</style>"
                 + "<div class=\"wide-only\">Hidden on wide</div>";

        Assert.DoesNotContain("Hidden on wide", AllText(_htmlParser.Parse(html, 800)));
        Assert.Contains("Hidden on wide", AllText(_htmlParser.Parse(html, 400)));
    }

    [Fact]
    public void Parse_UnknownViewportWidth_MediaRulesDoNotApply()
    {
        var html = "<style>@media screen and (max-width:480px){ .mobile-hide{ display:none } }</style>"
                 + "<div class=\"mobile-hide\">Visible</div>";

        // viewportWidth = 0 (default): no @media rule applies.
        Assert.Contains("Visible", AllText(_htmlParser.Parse(html)));
        Assert.Contains("Visible", AllText(_htmlParser.Parse(html, 0)));
    }

    [Fact]
    public void Parse_UnknownMediaCondition_RuleNeverApplies()
    {
        var html = "<style>@media (min-height: 500px){ .never{ display:none } }</style>"
                 + "<div class=\"never\">Visible</div>";

        // An unknown feature (min-height) must never hide the element, at any width.
        Assert.Contains("Visible", AllText(_htmlParser.Parse(html, 800)));
        Assert.Contains("Visible", AllText(_htmlParser.Parse(html, 500)));
    }

    [Fact]
    public void Parse_UnsupportedMediaQuery_RuleNeverApplies()
    {
        var html = "<style>@media print{ .no-print{ display:none } }</style>"
                 + "<div class=\"no-print\">Visible</div>";

        // 'print' is not all/screen: the rule never applies on screen.
        Assert.Contains("Visible", AllText(_htmlParser.Parse(html, 800)));
    }

    [Fact]
    public void Parse_StyleBlockInsideTable_IsCollected()
    {
        // Marketing emails place <style> blocks inside table cells.
        var html = "<table><tr><td><style>.cell-hide{display:none}</style></td></tr></table>"
                 + "<div class=\"cell-hide\">Hidden</div><p>Visible</p>";

        var root = _htmlParser.Parse(html);

        Assert.DoesNotContain("Hidden", AllText(root));
        Assert.Contains("Visible", AllText(root));
    }

    [Fact]
    public void Parse_UniversalRuleWithDisplayNone_RemovesEverything()
    {
        var html = "<style>*{display:none}</style><p>Gone</p>";

        Assert.DoesNotContain("Gone", AllText(_htmlParser.Parse(html)));
    }

    [Fact]
    public void Parse_NonMatchingClassRule_KeepsElement()
    {
        var html = "<style>.other{display:none}</style><div class=\"keep\">Visible</div>";

        Assert.Contains("Visible", AllText(_htmlParser.Parse(html)));
    }

    [Fact]
    public void Parse_CommentsInStyleBlock_AreIgnored()
    {
        var html = "<style>/* hide nothing */ .x{ /* c */ display:none }</style>"
                 + "<div class=\"x\">Hidden</div>";

        Assert.DoesNotContain("Hidden", AllText(_htmlParser.Parse(html)));
    }
}