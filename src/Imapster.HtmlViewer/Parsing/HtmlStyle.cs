namespace Imapster.HtmlViewer.Parsing;

/// <summary>
/// Represents CSS styles applied to an HTML element.
/// </summary>
public sealed class HtmlStyle
{
    // Font properties
    public string? FontFamily { get; set; }
    public double FontSize { get; set; } = 16; // Default 16px
    public bool FontWeightBold { get; set; }
    /// <summary>
    /// Whether a font-weight declaration was written for this element, so element defaults
    /// (bold headings, b/strong) yield to an explicit value such as 'font-weight: normal'.
    /// </summary>
    public bool FontWeightBoldSet { get; set; }
    public bool FontStyleItalic { get; set; }
    public bool FontStrikeThrough { get; set; }
    public bool FontUnderline { get; set; }

    // Text properties
    public string? Color { get; set; }
    public string? BackgroundColor { get; set; }
    public TextDecoration TextDecoration { get; set; } = TextDecoration.None;
    /// <summary>
    /// Whether 'text-decoration' was set explicitly; distinguishes the CSS value
    /// 'none' from "not set", so a styled link can opt out of the default underline.
    /// </summary>
    public bool TextDecorationSet { get; set; }
    public TextAlignment TextAlign { get; set; } = TextAlignment.Left;
    /// <summary>
    /// Whether a text-align declaration was written for this element (style attribute or
    /// stylesheet rule). 'inherit' does not count: it means "take the parent's value", which
    /// is what an element without any declaration does anyway.
    /// </summary>
    public bool TextAlignSet { get; set; }
    /// <summary>
    /// Whether <see cref="TextAlign"} comes from a deprecated presentational source (the
    /// 'align' attribute or the center element) rather than CSS. Browsers give such alignment
    /// the '-webkit-center' behaviour: it centers the element's own content but resolves to
    /// 'start' at a table boundary, so a layout table nested in a centered cell never leaks
    /// the centering into its text.
    /// </summary>
    public bool TextAlignFromAttribute { get; set; }
    public string? TextTransform { get; set; }
    public bool TextIndentSet { get; set; }
    public double TextIndent { get; set; }
    public bool LetterSpacingSet { get; set; }
    public double LetterSpacing { get; set; }

    /// <summary>
    /// Raw value of 'line-height' ("normal", a number, "24px", "150%"); null when unset.
    /// </summary>
    public string? LineHeight { get; set; }

    // Box model properties
    public bool MarginTopSet { get; set; }
    public double MarginTop { get; set; }
    public bool MarginRightSet { get; set; }
    public double MarginRight { get; set; }
    public bool MarginBottomSet { get; set; }
    public double MarginBottom { get; set; }
    public bool MarginLeftSet { get; set; }
    public double MarginLeft { get; set; }

    /// <summary>
    /// Whether the left/right margin was declared as 'auto' (e.g. the 'margin: 0 auto'
    /// shorthand that centres a fixed-width layout table in its containing block).
    /// </summary>
    public bool MarginLeftAuto { get; set; }
    public bool MarginRightAuto { get; set; }

    public bool PaddingTopSet { get; set; }
    public double PaddingTop { get; set; }
    public bool PaddingRightSet { get; set; }
    public double PaddingRight { get; set; }
    public bool PaddingBottomSet { get; set; }
    public double PaddingBottom { get; set; }
    public bool PaddingLeftSet { get; set; }
    public double PaddingLeft { get; set; }

    public bool WidthSet { get; set; }
    public double Width { get; set; }

    /// <summary>
    /// Percentage width ('width: 100%'), resolved by the layout engine against the available
    /// width. Wins over <see cref="Width"/> when both were declared: the last declaration in
    /// the style attribute is the one that counts, and only this property can represent it.
    /// </summary>
    public double? WidthPercent { get; set; }
    public bool HeightSet { get; set; }
    public double Height { get; set; }

    public bool BorderTopWidthSet { get; set; }
    public double BorderTopWidth { get; set; }
    public string? BorderTopColor { get; set; }
    public bool BorderRightWidthSet { get; set; }
    public double BorderRightWidth { get; set; }
    public string? BorderRightColor { get; set; }
    public bool BorderBottomWidthSet { get; set; }
    public double BorderBottomWidth { get; set; }
    public string? BorderBottomColor { get; set; }
    public bool BorderLeftWidthSet { get; set; }
    public double BorderLeftWidth { get; set; }
    public string? BorderLeftColor { get; set; }

    /// <summary>
    /// Corner radius of the background box (the 'border-radius' shorthand); 0 = square.
    /// </summary>
    public double CornerRadius { get; set; }

    // Display and positioning
    public string? Display { get; set; }
    public string? Position { get; set; }
    public CssFloat Float { get; set; }
    public bool TopSet { get; set; }
    public double Top { get; set; }
    public bool RightSet { get; set; }
    public double Right { get; set; }
    public bool BottomSet { get; set; }
    public double Bottom { get; set; }
    public bool LeftSet { get; set; }
    public double Left { get; set; }

    // List properties
    public string? ListStyleType { get; set; }
    public bool ListStylePositionSet { get; set; }
    public string? ListStylePosition { get; set; }

    // Vertical alignment
    public VerticalAlign VerticalAlign { get; set; } = VerticalAlign.Baseline;

    // White space handling
    public string? WhiteSpace { get; set; }

    /// <summary>
    /// Merges this style with a parent style, with this style's values taking precedence.
    /// Only CSS-inheritable properties flow down from the parent: box-model properties
    /// (margin, padding, border), dimensions (width, height), positioning and the
    /// background colour are never inherited - cloning the parent let one cell's padding
    /// shrink every nested table level and repeated a margin on every descendant, and an
    /// inherited background let nested tables paint white over their parent's borders
    /// and over text overflowing a neighbouring cell.
    /// </summary>
    public HtmlStyle MergeWith(HtmlStyle? parent)
    {
        var result = new HtmlStyle();

        if (parent is not null)
        {
            if (parent.FontFamily is not null) result.FontFamily = parent.FontFamily;
            result.FontSize = parent.FontSize;
            result.FontWeightBold = parent.FontWeightBold;
            result.FontStyleItalic = parent.FontStyleItalic;
            result.FontStrikeThrough = parent.FontStrikeThrough;
            result.FontUnderline = parent.FontUnderline;
            if (parent.Color is not null) result.Color = parent.Color;
            // background-color is not inherited: only an element's own style/bgcolor applies.
            if (parent.TextDecorationSet) { result.TextDecorationSet = true; result.TextDecoration = parent.TextDecoration; }
            result.TextAlign = parent.TextAlign;
            if (parent.TextAlignFromAttribute) result.TextAlignFromAttribute = true;
            if (parent.TextTransform is not null) result.TextTransform = parent.TextTransform;
            if (parent.TextIndentSet) { result.TextIndentSet = true; result.TextIndent = parent.TextIndent; }
            if (parent.LetterSpacingSet) { result.LetterSpacingSet = true; result.LetterSpacing = parent.LetterSpacing; }
            if (parent.ListStyleType is not null) result.ListStyleType = parent.ListStyleType;
            if (parent.ListStylePositionSet) { result.ListStylePositionSet = true; result.ListStylePosition = parent.ListStylePosition; }
            if (parent.VerticalAlign != VerticalAlign.Baseline) result.VerticalAlign = parent.VerticalAlign;
            if (parent.WhiteSpace is not null) result.WhiteSpace = parent.WhiteSpace;
        }

        if (FontFamily is not null) result.FontFamily = FontFamily;
        if (FontSize != 16) result.FontSize = FontSize;
        if (FontWeightBoldSet) result.FontWeightBold = FontWeightBold;
        else if (FontWeightBold) result.FontWeightBold = true;
        if (FontStyleItalic) result.FontStyleItalic = true;
        if (FontStrikeThrough) result.FontStrikeThrough = true;
        if (FontUnderline) result.FontUnderline = true;
        if (Color is not null) result.Color = Color;
        if (BackgroundColor is not null) result.BackgroundColor = BackgroundColor;
        if (TextDecorationSet) { result.TextDecorationSet = true; result.TextDecoration = TextDecoration; }
        // An element's own alignment source (a CSS declaration or the align attribute /
        // center element) wins over the inherited value - including an explicit 'left'
        // under a centered parent, which is how emails reset a centered layout cell.
        if (TextAlignSet || TextAlignFromAttribute) result.TextAlign = TextAlign;
        if (TextAlignFromAttribute) result.TextAlignFromAttribute = true;
        if (TextTransform is not null) result.TextTransform = TextTransform;
        if (TextIndentSet) { result.TextIndentSet = true; result.TextIndent = TextIndent; }
        if (LetterSpacingSet) { result.LetterSpacingSet = true; result.LetterSpacing = LetterSpacing; }
        if (MarginTopSet) { result.MarginTopSet = true; result.MarginTop = MarginTop; }
        if (MarginRightSet) { result.MarginRightSet = true; result.MarginRight = MarginRight; }
        if (MarginBottomSet) { result.MarginBottomSet = true; result.MarginBottom = MarginBottom; }
        if (MarginLeftSet) { result.MarginLeftSet = true; result.MarginLeft = MarginLeft; }
        if (MarginLeftAuto) result.MarginLeftAuto = true;
        if (MarginRightAuto) result.MarginRightAuto = true;
        if (PaddingTopSet) { result.PaddingTopSet = true; result.PaddingTop = PaddingTop; }
        if (PaddingRightSet) { result.PaddingRightSet = true; result.PaddingRight = PaddingRight; }
        if (PaddingBottomSet) { result.PaddingBottomSet = true; result.PaddingBottom = PaddingBottom; }
        if (PaddingLeftSet) { result.PaddingLeftSet = true; result.PaddingLeft = PaddingLeft; }
        if (WidthSet) { result.WidthSet = true; result.Width = Width; }
        if (WidthPercent is not null) result.WidthPercent = WidthPercent;
        if (HeightSet) { result.HeightSet = true; result.Height = Height; }
        if (BorderTopWidthSet) { result.BorderTopWidthSet = true; result.BorderTopWidth = BorderTopWidth; result.BorderTopColor = BorderTopColor; }
        if (BorderRightWidthSet) { result.BorderRightWidthSet = true; result.BorderRightWidth = BorderRightWidth; result.BorderRightColor = BorderRightColor; }
        if (BorderBottomWidthSet) { result.BorderBottomWidthSet = true; result.BorderBottomWidth = BorderBottomWidth; result.BorderBottomColor = BorderBottomColor; }
        if (BorderLeftWidthSet) { result.BorderLeftWidthSet = true; result.BorderLeftWidth = BorderLeftWidth; result.BorderLeftColor = BorderLeftColor; }
        if (CornerRadius != 0) result.CornerRadius = CornerRadius;
        if (Display is not null) result.Display = Display;
        if (Position is not null) result.Position = Position;
        // float is not an inherited property; only this style's own value applies.
        result.Float = Float;
        if (TopSet) { result.TopSet = true; result.Top = Top; }
        if (RightSet) { result.RightSet = true; result.Right = Right; }
        if (BottomSet) { result.BottomSet = true; result.Bottom = Bottom; }
        if (LeftSet) { result.LeftSet = true; result.Left = Left; }
        if (ListStyleType is not null) result.ListStyleType = ListStyleType;
        if (ListStylePositionSet) { result.ListStylePositionSet = true; result.ListStylePosition = ListStylePosition; }
        if (VerticalAlign != VerticalAlign.Baseline) result.VerticalAlign = VerticalAlign;
        if (WhiteSpace is not null) result.WhiteSpace = WhiteSpace;

        return result;
    }
}

/// <summary>
/// Text alignment options.
/// </summary>
public enum TextAlignment
{
    Left,
    Right,
    Center,
    Justify
}

/// <summary>
/// CSS float options (the 'float' property).
/// </summary>
public enum CssFloat
{
    None,
    Left,
    Right
}

/// <summary>
/// Vertical alignment options.
/// </summary>
public enum VerticalAlign
{
    Baseline,
    Sub,
    Super,
    Top,
    TextTop,
    Middle,
    Bottom,
    TextBottom
}

/// <summary>
/// Text decoration options.
/// </summary>
public enum TextDecoration
{
    None,
    Underline,
    LineThrough,
    Blink
}

/// <summary>
/// Helpers for the CSS 'display' property.
/// </summary>
public static class Display
{
    /// <summary>
    /// Checks whether the given display value hides the element (display: none).
    /// Optional '!' and 'important' suffixes (e.g. 'none !important') are ignored.
    /// </summary>
    public static bool IsNone(string? display)
    {
        if (string.IsNullOrWhiteSpace(display))
            return false;

        var value = display.Split(new[] { ' ', '!', '\t' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
        return value is not null && value.Equals("none", StringComparison.OrdinalIgnoreCase);
    }
}