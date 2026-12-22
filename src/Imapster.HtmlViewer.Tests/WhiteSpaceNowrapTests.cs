using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Regression tests for white-space: nowrap in the line-breaking engine: a narrow cell
/// with nowrap text must stay on a single line (the demo email's "Punten te besteden"
/// cell wrapped over multiple lines before).
/// </summary>
public class WhiteSpaceNowrapTests
{
    private readonly LayoutEngine _layoutEngine;
    private readonly HtmlParser _htmlParser;

    public WhiteSpaceNowrapTests()
    {
        _layoutEngine = new LayoutEngine();
        _htmlParser = new HtmlParser();
    }

    private static LayoutNode GetSingleCell(LayoutNode layoutRoot)
    {
        var table = layoutRoot.Children[0];
        var tbody = table.Children[0];
        var row = tbody.Children[0];
        return row.Children[0];
    }

    [Fact]
    public void Layout_NarrowCellWithNowrapText_StaysOnOneLine()
    {
        // Arrange
        var html = @"
            <table>
                <tr>
                    <td style='white-space: nowrap;'>Punten te besteden bij jouw favoriete sportwinkels</td>
                </tr>
            </table>";

        // Act - a narrow width that wraps the same text without nowrap
        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 150);

        // Assert
        var cell = GetSingleCell(layoutRoot);
        var line = Assert.Single(cell.LineBoxes);
        Assert.Equal("Punten te besteden bij jouw favoriete sportwinkels", line.Text);
    }

    [Fact]
    public void Layout_NarrowCellWithoutNowrap_WrapsOverMultipleLines()
    {
        // Arrange
        var html = @"
            <table>
                <tr>
                    <td>Punten te besteden bij jouw favoriete sportwinkels</td>
                </tr>
            </table>";

        // Act - the same narrow width used by the nowrap test
        var htmlRoot = _htmlParser.Parse(html);
        var layoutRoot = _layoutEngine.Layout(htmlRoot, 150);

        // Assert - without nowrap the text wraps, proving the narrow width forces wrapping
        var cell = GetSingleCell(layoutRoot);
        Assert.True(cell.LineBoxes.Count > 1,
            $"Expected the narrow cell to wrap, got {cell.LineBoxes.Count} line(s)");
    }
}