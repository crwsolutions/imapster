using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// The CTA pattern (an inline &lt;a&gt; with background/padding inside a table cell) must
/// carry its box through layout at any viewport width: the line's style span has to point
/// at the link node (the box owner), not at the bare text child, so the renderer can paint
/// the background behind the label. A regression test for the CTA link losing its fill at
/// wide windows, where the renderer draws the link's own line.
/// </summary>
public class InlineCtaSpanBoxTests
{
    private readonly LayoutEngine _layoutEngine = new();
    private readonly HtmlParser _htmlParser = new();

    private const string CtaHtml =
        "<table><tr><td style=\"background:#fff8e1; padding:20px;\">" +
        "<a href=\"https://example.com\" style=\"background:#c0392b; border-radius:4px; color:#ffffff; display:inline-block; padding:12px 28px; text-decoration:none;\">Aanvraag annuleren</a>" +
        "</td></tr></table>";

    [Theory]
    [InlineData(640)]
    [InlineData(1240)]
    public void CtaLink_SpanSourceCarriesTheBox(int viewport)
    {
        var htmlRoot = _htmlParser.Parse(CtaHtml);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, viewport);

        LayoutNode? link = null;
        void Find(LayoutNode node)
        {
            if (node.Href is not null)
                link = node;
            foreach (var child in node.Children)
                Find(child);
        }
        Find(layoutRoot);

        Assert.NotNull(link);
        Assert.Equal("#c0392b", link!.BackgroundColor);

        var line = Assert.Single(link.LineBoxes);
        var span = Assert.Single(line.StyleSpans);
        // The span must be sourced from the link (the box owner), not the text child:
        // only the link node carries the background, padding and radius.
        Assert.Same(link, span.SourceNode);
        Assert.NotNull(span.SourceNode!.BackgroundColor);
        Assert.True(span.SourceNode.PaddingLeft > 0);
    }
}