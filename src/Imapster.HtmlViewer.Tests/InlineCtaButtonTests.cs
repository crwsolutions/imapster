using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Reproduces the Canon showcase email bug where the "Bestel nu" CTA - an &lt;a&gt; styled
/// as a pill button (background, padding, border, border-radius) - was invisible: inline
/// nodes never get their box painted, so the white uppercase text sat on the white canvas.
/// </summary>
public class InlineCtaButtonTests
{
    private readonly LayoutEngine _layoutEngine;
    private readonly HtmlParser _htmlParser;

    public InlineCtaButtonTests()
    {
        _layoutEngine = new LayoutEngine();
        _htmlParser = new HtmlParser();
    }

    // The CTA pattern from the demo showcase email (Canon "Bestel nu" button), including
    // the Outlook-only VML conditional comment and the mso-hide property.
    private const string CtaHtml = @"
        <body>
        <table><tr><td>
            <div>
                <!--[if mso]><v:roundrect>Bestel nu</v:roundrect><![endif]-->
                <a href=""https://example.com/bestel""
                   style=""font-size: 16px; line-height: 1; font-weight: 500; padding: 10px 32px; background-color: #cc0000; color: #ffffff !important; border:1px solid #cc0000; border-radius:25px; display:inline-block; font-family:'Montserrat', Arial, Helvetica Neue, Helvetica, sans-serif; text-align:center; text-transform: uppercase; text-decoration:none; mso-hide:all;"">Bestel nu</a>
            </div>
        </td></tr></table>
        </body>";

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

    private static LineBox? FindLineWithText(LayoutNode node, string text)
    {
        foreach (var line in node.LineBoxes)
        {
            if (line.Text.Contains(text, StringComparison.OrdinalIgnoreCase))
                return line;
        }
        foreach (var child in node.Children)
        {
            var found = FindLineWithText(child, text);
            if (found is not null)
                return found;
        }
        return null;
    }

    [Fact]
    public void CtaLink_KeepsItsBoxStyle()
    {
        var htmlRoot = _htmlParser.Parse(CtaHtml);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 800);

        var link = FindByType(layoutRoot, HtmlElementType.Link);

        Assert.NotNull(link);
        Assert.Equal("#cc0000", link!.BackgroundColor);
        Assert.Equal("#ffffff", link.TextColor);
        Assert.Equal(10, link.PaddingTop);
        Assert.Equal(32, link.PaddingLeft);
        Assert.Equal(1, link.BorderTopWidth);
        Assert.Equal(25, link.CornerRadius);
    }

    [Fact]
    public void CtaLink_LineGrowsToFitTheButtonBox()
    {
        var htmlRoot = _htmlParser.Parse(CtaHtml);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 800);

        var line = FindLineWithText(layoutRoot, "bestel");

        // The line must fit the button box: text content (>= 16px) plus 2x10px padding
        // plus 2x1px border. A plain text line (~21px) would fail this.
        Assert.NotNull(line);
        Assert.True(
            line!.Height >= 16 + 20 + 2,
            $"Line height {line.Height:F0} is too small for the button box (needs >= 38).");
    }

    [Fact]
    public void CtaLink_TextDecorationNoneSuppressesTheLinkUnderline()
    {
        var htmlRoot = _htmlParser.Parse(CtaHtml);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 800);

        var link = FindByType(layoutRoot, HtmlElementType.Link);

        // text-decoration: none must be distinguishable from "not set" so the renderer
        // does not add its default link underline inside the button.
        Assert.NotNull(link);
        Assert.True(link!.TextDecorationExplicit);
    }
}