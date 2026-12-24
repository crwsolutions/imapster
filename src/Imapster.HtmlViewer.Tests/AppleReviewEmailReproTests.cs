using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Reproduction for the Apple App Store review email (the showcase): a full-width body
/// table, a centered 600px layout column via <c>td align="center"</c>, paragraphs that must
/// stay left-aligned inside that column, and an <c>h3</c> with <c>font-weight:600</c>
/// ("App Version") that must render bold.
/// </summary>
public class AppleReviewEmailReproTests
{
    private readonly LayoutEngine _layoutEngine = new();
    private readonly HtmlParser _htmlParser = new();

    /// <summary>
    /// The email's skeleton: body table declared as width:600px then width:100% (the last
    /// declaration wins), a centered cell holding a 600px section table with paragraphs and
    /// an h3, plus a 590px nested box with auto margins.
    /// </summary>
    private const string EmailHtml = @"
        <table class=""body"" style=""border-collapse:collapse; width:600px; width:100%;"">
            <tr>
                <td align=""center"" valign=""top"">
                    <table class=""section"" width=""600"" style=""margin:0 auto; text-align:inherit; width:600px;"">
                        <tr>
                            <td>
                                <p style=""margin:0;"">Hello Colin,</p>
                                <h3 style=""margin:18px 0 0; font-weight:600;"">App Version</h3>
                                <table width=""590"" style=""margin:30px auto 0; width:590px;"">
                                    <tr>
                                        <td>
                                            <div style=""margin:10px;"">Inner box text</div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>";

    private (LayoutNode Root, LayoutNode BodyTable, LayoutNode CenterTd, LayoutNode Section, LayoutNode Paragraph, LayoutNode Heading, LayoutNode NestedBox) LayoutEmail(double width = 800)
    {
        var htmlRoot = _htmlParser.Parse(EmailHtml);
        var root = _layoutEngine.Layout(htmlRoot, width);

        var bodyTable = root.Children[0];
        var centerTd = bodyTable.Children[0].Children[0].Children[0];
        var section = centerTd.Children[0];
        var paragraph = section.Children[0].Children[0].Children[0].Children[0];
        var heading = paragraph.Parent!.Children[1];
        var nestedBox = heading.Parent!.Children[2];
        return (root, bodyTable, centerTd, section, paragraph, heading, nestedBox);
    }

    [Fact]
    public void Layout_BodyTable_PercentageWidthWinsOverEarlierFixedWidth()
    {
        // The body table declares width:600px and then width:100%; the last declaration is
        // the one that counts, so the table fills the viewport instead of hugging the left.
        var (_, bodyTable, _, _, _, _, _) = LayoutEmail(800);

        Assert.Equal(800, bodyTable.Width, 1);
    }

    [Fact]
    public void Layout_CenteredCell_ColumnIsCenteredInViewport()
    {
        var (_, _, _, section, _, _, _) = LayoutEmail(800);

        // The 600px section sits centered in the 800px cell: (800 - 600) / 2 = 100.
        Assert.Equal(100, section.X, 1);
    }

    [Fact]
    public void Layout_TextInsideNestedLayoutTable_StaysLeftAligned()
    {
        var (_, _, _, _, paragraph, _, _) = LayoutEmail(800);

        // The centered cell centers the column, not the text inside it (Chrome resolves the
        // presentational alignment to 'start' at the table boundary), so the paragraph's
        // lines start at the column's left edge.
        Assert.NotEmpty(paragraph.LineBoxes);
        Assert.Equal(0, paragraph.LineBoxes[0].X, 1);
    }

    [Fact]
    public void Layout_DirectTextInCenteredCell_IsCentered()
    {
        var html = @"
            <table style=""width:400px;"">
                <tr><td align=""center"">hi</td></tr>
            </table>";
        var htmlRoot = _htmlParser.Parse(html);
        var root = _layoutEngine.Layout(htmlRoot, 800);
        var td = root.Children[0].Children[0].Children[0].Children[0];

        Assert.NotEmpty(td.LineBoxes);
        Assert.True(td.LineBoxes[0].X > 0, $"Direct text in a centered cell should be centered, line X was {td.LineBoxes[0].X}");
    }

    [Fact]
    public void Layout_NestedFixedWidthBox_IsCenteredInColumnByAutoMargins()
    {
        var (_, _, _, _, _, _, nestedBox) = LayoutEmail(800);

        // The 590px box with 'margin: 30px auto 0' centres in the 600px column: X = 5.
        Assert.Equal(590, nestedBox.Width, 1);
        Assert.Equal(5, nestedBox.X, 1);
    }

    [Fact]
    public void Layout_HeadingWithFontWeight600_IsBold()
    {
        var (_, _, _, _, _, heading, _) = LayoutEmail(800);

        Assert.True(heading.FontBold, "'App Version' (h3, font-weight:600) should render bold");
    }

    [Fact]
    public void Parse_FontWeight600_IsBold()
    {
        var htmlRoot = _htmlParser.Parse("<p style=\"font-weight:600;\">App Version</p>");

        Assert.True(htmlRoot.Children[0].Style!.FontWeightBold);
    }

    [Fact]
    public void Parse_Heading_IsBoldByDefault()
    {
        var htmlRoot = _htmlParser.Parse("<h3>Review Environment</h3>");

        Assert.True(htmlRoot.Children[0].Style!.FontWeightBold);
    }

    [Fact]
    public void Parse_HeadingWithExplicitFontWeight_NormalStaysNormal()
    {
        var htmlRoot = _htmlParser.Parse("<h3 style=\"font-weight:normal;\">Review Environment</h3>");

        Assert.False(htmlRoot.Children[0].Style!.FontWeightBold);
    }

    [Fact]
    public void Parse_AlignAttribute_ExplicitStyleWins()
    {
        // The footer paragraph of the email carries align="center" and text-align:left;
        // the declaration wins, the deprecated attribute is ignored.
        var html = "<td align=\"center\" style=\"text-align:left;\">footer</td>";
        var htmlRoot = _htmlParser.Parse(html);
        var td = htmlRoot.Children[0];

        Assert.Equal(Imapster.HtmlViewer.Parsing.TextAlignment.Left, td.Style!.TextAlign);
    }

    [Fact]
    public void Layout_MarginAuto_CentersBlockChild()
    {
        var html = @"
            <div style=""width:800px;"">
                <table style=""width:200px; margin:0 auto;""><tr><td>x</td></tr></table>
            </div>";
        var htmlRoot = _htmlParser.Parse(html);
        var root = _layoutEngine.Layout(htmlRoot, 800);
        var table = root.Children[0].Children[0];

        Assert.Equal(300, table.X, 1);
    }

    [Fact]
    public void Layout_BlockChildWithLeftMargin_IsOffsetByIt()
    {
        // The gray box of the review email insets its text with a 'margin:30px' div: the
        // content width excludes the margin, so the offset must be applied as well or the
        // text hugs the box edge with dead space on the right.
        var html = @"
            <table width=""590""><tr><td>
                <div style=""margin:30px;"">Hello,</div>
            </td></tr></table>";
        var htmlRoot = _htmlParser.Parse(html);
        var root = _layoutEngine.Layout(htmlRoot, 800);
        var div = root.Children[0].Children[0].Children[0].Children[0].Children[0];

        Assert.Equal(30, div.X, 1);
        Assert.Equal(530, div.Width, 1);
    }
}