using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Reproduces the demo showcase bug where a container mixes inline text (with &lt;br/&gt;)
/// and block-level headings (&lt;h3&gt;). The block child was positioned at the same Y as
/// the preceding inline run, so the two were drawn on top of each other.
/// </summary>
public class InlineRunBeforeBlockTests
{
    private readonly LayoutEngine _layoutEngine;
    private readonly HtmlParser _htmlParser;

    public InlineRunBeforeBlockTests()
    {
        _layoutEngine = new LayoutEngine();
        _htmlParser = new HtmlParser();
    }

    private static LayoutNode? FindByType(LayoutNode node, HtmlElementType type)
    {
        if (node.HtmlNode?.Type == type)
            return node;
        foreach (var child in node.Children)
        {
            var found = FindByType(child, type);
            if (found is not null)
                return found;
        }
        return null;
    }

    [Fact]
    public void Layout_HeadingAfterInlineRun_IsPositionedBelowTheInlineRun()
    {
        // A div that mixes inline text (broken with <br/>) and a block <h3>, matching the
        // App Store review email in the demo showcase.
        var html = @"
            <body>
            <div>
                Hello,<br/><br/>Thank you for submitting your items for review.<br/><br/>
                <h3>Review Environment</h3>
            </div>
            </body>";

        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 800);

        var div = FindByType(layoutRoot, HtmlElementType.Div);
        var heading = FindByType(layoutRoot, HtmlElementType.Heading);

        Assert.NotNull(div);
        Assert.NotNull(heading);

        // The div's inline run (its own line boxes) must sit above the heading.
        var inlineBottom = div.LineBoxes.Count > 0
            ? div.LineBoxes.Max(l => l.Y + l.Height)
            : 0;

        // The heading is a block child of the div; its Y is relative to the div's border box.
        Assert.True(
            heading.Y >= inlineBottom,
            $"Heading (Y={heading.Y:F0}) must be below the inline run (bottom={inlineBottom:F0}), not overlapping it.");
    }
}