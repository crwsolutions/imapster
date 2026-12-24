using Imapster.HtmlViewer.Rendering;
using SkiaSharp;
using Xunit;
using HtmlViewerControl = Imapster.HtmlViewer.Rendering.HtmlViewer;

namespace Imapster.HtmlViewer.Tests;

/// <summary>
/// Email font stacks ("system, -apple-system, 'Segoe UI', sans-serif") are not a single
/// family: a naive FromFamilyName lookup falls back to the default family and silently drops
/// the requested weight, which drew bold and italic text at normal weight.
/// </summary>
public class TypefaceResolutionTests
{
    private const string FontStack = "system,-apple-system,-webkit-system-font,SFNSText,'Segoe UI','Helvetica Neue',Helvetica,Arial,sans-serif";

    [Fact]
    public void ResolveTypeface_FontStackBold_KeepsBoldWeight()
    {
        using var typeface = HtmlViewerControl.ResolveTypeface(FontStack, SKFontStyleWeight.Bold, SKFontStyleSlant.Upright);

        Assert.Equal((int)SKFontStyleWeight.Bold, typeface.FontStyle.Weight);
    }

    [Fact]
    public void ResolveTypeface_FontStackItalic_KeepsItalicSlant()
    {
        using var typeface = HtmlViewerControl.ResolveTypeface(FontStack, SKFontStyleWeight.Normal, SKFontStyleSlant.Italic);

        Assert.Equal(SKFontStyleSlant.Italic, typeface.FontStyle.Slant);
    }

    [Fact]
    public void ResolveTypeface_KnownFamilyBold_UsesThatFamily()
    {
        using var typeface = HtmlViewerControl.ResolveTypeface("Arial", SKFontStyleWeight.Bold, SKFontStyleSlant.Upright);

        Assert.Equal("Arial", typeface.FamilyName);
        Assert.Equal((int)SKFontStyleWeight.Bold, typeface.FontStyle.Weight);
    }

    [Fact]
    public void ResolveTypeface_UnknownFamilyBold_KeepsBoldWeight()
    {
        using var typeface = HtmlViewerControl.ResolveTypeface("NoSuchFamilyXYZ", SKFontStyleWeight.Bold, SKFontStyleSlant.Upright);

        Assert.Equal((int)SKFontStyleWeight.Bold, typeface.FontStyle.Weight);
    }

    [Fact]
    public void ResolveTypeface_FontStackNormal_NormalWeight()
    {
        using var typeface = HtmlViewerControl.ResolveTypeface(FontStack, SKFontStyleWeight.Normal, SKFontStyleSlant.Upright);

        Assert.Equal((int)SKFontStyleWeight.Normal, typeface.FontStyle.Weight);
    }
}