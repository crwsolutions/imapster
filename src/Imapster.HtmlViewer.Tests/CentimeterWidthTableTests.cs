using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Regression tests for the payment-schedule table of the demo email (NIKKI): a table
/// with <c>width:16cm</c> and four <c>width:4cm</c> cells in a container narrower than
/// 16cm. Centimeter widths used to parse as 0, which made every cell "fixed at 0" so
/// the row laid all four cells out on top of each other at X = 0.
/// </summary>
public class CentimeterWidthTableTests
{
    private const string PaymentScheduleHtml = @"
        <div><table cellspacing=""0"" cellpadding=""0"" width=""16cm"" style=""width:16cm""><tbody>
            <tr><td style=""width:4cm;"" width=""4cm"">Termijn</td><td style=""width:4cm; text-align:right;"">Te betalen bedrag</td><td style=""width:4cm; text-align:right;"">Voldaan</td><td style=""width:4cm; text-align:right;"">Betaaldatum</td></tr>
            <tr><td style=""width:4cm;"" width=""4cm"">Termijn 1</td><td style=""width:4cm; text-align:right;"">11-09-2026</td></tr>
        </tbody></table></div>";

    private static LayoutNode FindFirst(LayoutNode node, Func<LayoutNode, bool> predicate)
    {
        if (predicate(node))
            return node;
        foreach (var child in node.Children)
        {
            var found = FindFirst(child, predicate);
            if (found is not null)
                return found;
        }
        return null!;
    }

    [Fact]
    public void Layout_CentimeterWidthCells_AreSideBySideNotOverlapping()
    {
        var engine = new LayoutEngine();
        var htmlRoot = new HtmlParser().Parse(PaymentScheduleHtml);
        var layoutRoot = engine.Layout(htmlRoot, 500);
        var row = FindFirst(layoutRoot, n => n.HtmlNode?.Type == HtmlElementType.TableRow);

        var cells = row.Children.Where(c => c.LayoutType == LayoutType.Block).ToList();
        Assert.Equal(4, cells.Count);

        // Every cell gets a real width and starts to the right of the previous one:
        // no two cells share the same X with positive width (the overlap bug).
        double expectedX = 0;
        foreach (var cell in cells)
        {
            Assert.True(cell.Width > 0, $"Cell width must be positive, got {cell.Width}");
            Assert.Equal(expectedX, cell.X, 1);
            expectedX += cell.Width;
        }

        // The scaled cells still fill the row.
        Assert.True(expectedX <= 500.01);
        Assert.True(expectedX > 400, $"Cells should use most of the row, got {expectedX}");
    }

    [Fact]
    public void Layout_CentimeterWidthTable_ClampsToContainer()
    {
        var engine = new LayoutEngine();
        var htmlRoot = new HtmlParser().Parse(PaymentScheduleHtml);
        var layoutRoot = engine.Layout(htmlRoot, 500);

        var table = FindFirst(layoutRoot, n => n.HtmlNode?.Type == HtmlElementType.Table);
        Assert.True(table.Width <= 500, "A 16cm table must clamp to the container width");
    }

    [Fact]
    public void Layout_UnparseableWidthCell_FallsBackToFlexible()
    {
        // Defensive: a cell whose explicit width resolves to nothing must stay flexible
        // instead of starving the row (all cells at X = 0 with width 0).
        var engine = new LayoutEngine();
        var html = @"<table><tr><td style=""width:zzz"">A</td><td>B</td></tr></table>";
        var htmlRoot = new HtmlParser().Parse(html);
        var layoutRoot = engine.Layout(htmlRoot, 400);

        var row = FindFirst(layoutRoot, n => n.HtmlNode?.Type == HtmlElementType.TableRow);
        var cells = row.Children.Where(c => c.LayoutType == LayoutType.Block).ToList();
        Assert.Equal(2, cells.Count);
        Assert.True(cells.All(c => c.Width > 0));
        Assert.True(cells[1].X > cells[0].X);
    }
}