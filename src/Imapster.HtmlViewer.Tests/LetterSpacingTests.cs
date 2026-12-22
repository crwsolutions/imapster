using Imapster.HtmlViewer.Layout;
using Imapster.HtmlViewer.Parsing;
using Imapster.HtmlViewer.Rendering;
using SkiaSharp;
using Xunit;
using HtmlViewerControl = Imapster.HtmlViewer.Rendering.HtmlViewer;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Tests for CSS letter-spacing: parsing, inheritance and the spaced text measurement
/// that keeps layout widths in sync with the per-glyph drawing.
/// </summary>
public class LetterSpacingTests
{
    private readonly HtmlParser _parser = new();
    private readonly LayoutEngine _engine = new();

    [Fact]
    public void ParseInlineStyles_LetterSpacingPx_SetsStyle()
    {
        var htmlRoot = _parser.Parse("<p style=\"letter-spacing:2px\">Shop heren</p>");

        Assert.Equal(2, htmlRoot.Children[0].Style.LetterSpacing);
        Assert.True(htmlRoot.Children[0].Style.LetterSpacingSet);
    }

    [Fact]
    public void MergeWith_LetterSpacing_IsInheritedAndOverridable()
    {
        var parent = new HtmlStyle { LetterSpacingSet = true, LetterSpacing = 2 };

        var inherited = new HtmlStyle().MergeWith(parent);
        Assert.Equal(2, inherited.LetterSpacing);

        var overridden = new HtmlStyle { LetterSpacingSet = true, LetterSpacing = 0 }.MergeWith(parent);
        Assert.Equal(0, overridden.LetterSpacing);
    }

    [Fact]
    public void ParseInlineStyles_LetterSpacingNormal_ResolvesToZero()
    {
        var htmlRoot = _parser.Parse("<p style=\"letter-spacing:normal\">text</p>");

        Assert.True(htmlRoot.Children[0].Style.LetterSpacingSet);
        Assert.Equal(0, htmlRoot.Children[0].Style.LetterSpacing);
    }

    [Fact]
    public void Layout_SpacedText_IsWiderByTrackingTimesGaps()
    {
        var plain = LayoutFirstLine("<p>WWWW</p>");
        var spaced = LayoutFirstLine("<p style=\"letter-spacing:4px\">WWWW</p>");

        // 4 glyphs, 3 inter-glyph gaps of 4px each.
        Assert.True(spaced > plain, $"Spaced line ({spaced}) should be wider than plain line ({plain}).");
        Assert.InRange(spaced, plain + 12 - 1.5, plain + 12 + 1.5);
    }

    [Fact]
    public void Layout_ChildInheritsParentLetterSpacing()
    {
        var htmlRoot = _parser.Parse("<table><tr><td style=\"letter-spacing:2px\"><span>CTA</span></td></tr></table>");
        var layoutRoot = _engine.Layout(htmlRoot, 800);

        var span = FindLayoutNode(layoutRoot, n => n.HtmlNode?.Type == HtmlElementType.Span);
        Assert.NotNull(span);
        Assert.Equal(2, span!.LetterSpacing);
    }

    [Fact]
    public void MeasureTextSpaced_ZeroMatchesPlain_WithSpacingAddsTrackingPerGap()
    {
        using var typeface = SKTypeface.Default;
        using var font = new SKFont(typeface) { Size = 16 };

        const string text = "AB";
        var glyphWidth = font.MeasureText("A") + font.MeasureText("B");

        Assert.Equal(font.MeasureText(text), HtmlViewerControl.MeasureTextSpaced(font, text, 0));
        Assert.Equal(glyphWidth + 3, HtmlViewerControl.MeasureTextSpaced(font, text, 3), precision: 9);
    }

    private double LayoutFirstLine(string html)
    {
        var layoutRoot = _engine.Layout(_parser.Parse(html), 800);
        var line = FindLayoutNode(layoutRoot, n => n.LineBoxes.Count > 0)!.LineBoxes[0];
        return line.Width;
    }

    private static LayoutNode? FindLayoutNode(LayoutNode root, Func<LayoutNode, bool> predicate)
    {
        if (predicate(root))
            return root;
        foreach (var child in root.Children)
        {
            var found = FindLayoutNode(child, predicate);
            if (found is not null)
                return found;
        }
        return null;
    }
}