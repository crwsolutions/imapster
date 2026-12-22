using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Xunit;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Reproduction for the ZorgDomein hang. Mirrors the real email's structure (nested
/// tables, font-wrapped logo cell, body paragraphs) and simulates the actual render
/// recursion (RenderNode + RenderInlineContent + FindChildLineBox) to count how many
/// times the logo line is rendered. The hang means the count is large (the same line
/// walked from every ancestor that holds a copy of it).
/// </summary>
public class ZorgDomeinReproTests
{
    /// <summary>
    /// A realistic nested-table email: outer table, header row with a logo cell
    /// (font-wrapped), body rows. The logo is a remote image (placeholder path).
    /// </summary>
    private const string EmailHtml =
        @"<table width=""664"" cellpadding=""0"" cellspacing=""0"">
  <tr><td width=""664"">
    <table cellpadding=""0"" cellspacing=""0"" width=""664"">
      <tr><td align=""center"" style=""padding: 10px 0;"">
        <font face=""Arial"" size=""2"">
          <img src=""https://www.zorgdomein.nl/assets/mail/patientnotification/img/zd-logo.png"" alt=""ZorgDomein logo"" width=""150"" height=""49""/>
        </font>
      </td></tr>
    </table>
  </td></tr>
  <tr><td width=""664"" style=""padding: 20px;"">
    <p style=""font-family: Arial; font-size: 14px;"">Belangrijke informatie over uw verwijzing</p>
  </td></tr>
  <tr><td width=""664"" style=""padding: 20px;"">
    <p style=""font-family: Arial; font-size: 14px;"">Geachte patiente,</p>
    <p style=""font-family: Arial; font-size: 14px;"">Hierbij ontvangt u belangrijke informatie over uw verwijzing. Wij verzoeken u vriendelijk om de bijgesloten documenten in te dienen.</p>
  </td></tr>
</table>";

    [Fact]
    public void NestedTable_WithFontWrappedLogo_CountRenderEntries()
    {
        var engine = new LayoutEngine();
        engine.ImageProvider = null;
        var htmlRoot = new HtmlParser().Parse(EmailHtml);
        var layoutRoot = engine.Layout(htmlRoot, 664);

        Console.WriteLine("=== Line boxes (node, X, text) ===");
        int totalLines = 0;
        LayoutNode? fontNode = null;
        void Dump(LayoutNode node, double xOff, int depth)
        {
            if (node.HtmlNode?.TagName == "font")
                fontNode = node;
            for (var i = 0; i < node.LineBoxes.Count; i++)
            {
                var line = node.LineBoxes[i];
                var objects = line.Text.Count(c => c == '\uFFFC');
                totalLines++;
                var tag = node.HtmlNode?.TagName ?? node.HtmlNode?.Type.ToString() ?? "?";
                Console.WriteLine($"{new string(' ', depth * 2)}[{tag}] nodeX={node.X:F0} box#{i} x={line.X:F0} absX={xOff + line.X:F0} w={line.Width:F0} len={line.Text.Length} obj={objects} spans={line.StyleSpans.Count}");
            }
            foreach (var child in node.Children)
                Dump(child, xOff + child.X, depth + 1);
        }
        Dump(layoutRoot, 0, 0);
        Console.WriteLine($"TOTAL LINES: {totalLines}");

        // The <font> node should have exactly ONE line box (the logo line), not one per
        // line the parent spans. Before the fix, the same line box was added once per
        // overlapping line, so a child spanning N lines had N copies in its LineBoxes.
        if (fontNode is not null)
        {
            Console.WriteLine($"FONT node LineBoxes.Count: {fontNode.LineBoxes.Count}");
            Assert.True(fontNode.LineBoxes.Count <= 1,
                $"The <font> node has {fontNode.LineBoxes.Count} line boxes (should be <=1). The same line box was added once per overlapping line.");
        }

        // Simulate the actual render recursion: RenderNode + RenderInlineContent +
        // FindChildLineBox. Count how many times the logo line (text = single \uFFFC) is
        // rendered.
        var logoRenders = new List<(LayoutNode node, LineBox line, double x)>();
        SimulateRender(layoutRoot, 0, 0, logoRenders, depth: 0);
        var logoEntries = logoRenders.Where(e => IsLogoLine(e.line)).ToList();

        Console.WriteLine($"LOGO line render entries: {logoEntries.Count}");
        foreach (var (node, line, x) in logoEntries)
        {
            var tag = node.HtmlNode?.TagName ?? node.HtmlNode?.Type.ToString() ?? "?";
            Console.WriteLine($"  [{tag}] x={x:F0} line.X={line.X:F0}");
        }

        // The hang is this: the logo line is rendered once per ancestor that holds a copy
        // of it. A sane layout renders it once (or at most a couple times); 67+ is the bug.
        Assert.True(logoEntries.Count <= 3,
            $"The logo line is rendered {logoEntries.Count} times (should be <=3). The render recursion re-walks it from every ancestor that holds a copy.");
    }

    /// <summary>
    /// Mirrors RenderNode + RenderInlineContent: block children are rendered at their
    /// offset, inline content is rendered through RenderInlineContent (LineBoxes +
    /// FindChildLineBox or per-child recursion). Each render entry is logged with the
    /// absolute X (offsetX + line.X).
    /// </summary>
    private static void SimulateRender(LayoutNode node, double offsetX, double offsetY, List<(LayoutNode node, LineBox line, double x)> entries, int depth)
    {
        if (depth > 50) return;

        // Block children first (RenderNode).
        foreach (var child in node.Children)
        {
            if (child.LayoutType == LayoutType.Block)
                SimulateRender(child, offsetX + child.X, offsetY + child.Y, entries, depth + 1);
        }

        // Inline content (RenderInlineContent).
        var contentOffsetX = offsetX + node.PaddingLeft + node.BorderLeftWidth;
        var contentOffsetY = offsetY + node.PaddingTop + node.BorderTopWidth;
        SimulateInlineContent(node, contentOffsetX, contentOffsetY, entries, depth);
    }

    private static void SimulateInlineContent(LayoutNode node, double offsetX, double offsetY, List<(LayoutNode node, LineBox line, double x)> entries, int depth)
    {
        if (depth > 50) return;

        if (node.LineBoxes.Count > 0)
        {
            var hasInlineChildrenWithLineBoxes = node.Children.Any(c =>
                c.LayoutType == LayoutType.Inline && c.LineBoxes.Count > 0);

            if (hasInlineChildrenWithLineBoxes)
            {
                foreach (var parentLineBox in node.LineBoxes)
                {
                    var childLineBox = FindChildLineBoxFor(node, parentLineBox);
                    if (childLineBox != null)
                    {
                        var (child, cb) = childLineBox.Value;
                        var x = offsetX + parentLineBox.X;
                        var y = offsetY + parentLineBox.Y;
                        entries.Add((child, cb, x));
                    }
                    else
                    {
                        var x = offsetX + parentLineBox.X;
                        var y = offsetY + parentLineBox.Y;
                        entries.Add((node, parentLineBox, x));
                    }
                }
            }
            else
            {
                foreach (var lineBox in node.LineBoxes)
                {
                    var x = offsetX + lineBox.X;
                    var y = offsetY + lineBox.Y;
                    entries.Add((node, lineBox, x));
                }
            }
        }
        else
        {
            foreach (var child in node.Children)
            {
                if (child.LayoutType == LayoutType.Inline)
                {
                    SimulateInlineContent(child, offsetX + child.X, offsetY + child.Y, entries, depth + 1);
                }
            }
        }
    }

    /// <summary>
    /// Mirrors FindChildLineBox: first a text+X match, then a text-only match.
    /// </summary>
    private static (LayoutNode node, LineBox line)? FindChildLineBoxFor(LayoutNode node, LineBox parentLineBox)
    {
        foreach (var child in node.Children)
        {
            if (child.LayoutType == LayoutType.Inline && child.LineBoxes.Count > 0)
            {
                foreach (var lineBox in child.LineBoxes)
                {
                    if (lineBox.Text == parentLineBox.Text &&
                        Math.Abs((child.X + lineBox.X) - parentLineBox.X) < 0.01)
                    {
                        return (child, lineBox);
                    }
                }
            }
        }

        foreach (var child in node.Children)
        {
            if (child.LayoutType == LayoutType.Inline && child.LineBoxes.Count > 0)
            {
                foreach (var lineBox in child.LineBoxes)
                {
                    if (lineBox.Text == parentLineBox.Text && !string.IsNullOrEmpty(lineBox.Text))
                    {
                        return (child, lineBox);
                    }
                }
            }
        }

        return null;
    }

    private static bool IsLogoLine(LineBox line)
    {
        return line.Text.Length == 1 && line.Text[0] == '\uFFFC';
    }
}
