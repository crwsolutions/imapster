using System.Globalization;

namespace Imapster.HtmlViewer.Parsing;

/// <summary>
/// Applies one CSS declaration to an <see cref="HtmlStyle"/>. Shared by the inline style
/// attribute path and the stylesheet rule path, so both understand the same properties
/// (including the shorthand logic for margin/padding/border/border-radius).
/// </summary>
public static class CssPropertyApplier
{
    /// <summary>
    /// Applies a single declaration. The trailing <c>!important</c> modifier is stripped
    /// from the value: inline styles always win over stylesheet rules, so the modifier
    /// carries no extra weight here.
    /// </summary>
    public static void Apply(HtmlStyle style, string property, string propertyValue)
    {
        propertyValue = StripImportant(propertyValue);

        switch (property)
        {
            case "font-family":
                style.FontFamily = propertyValue.Trim('"', ' ');
                break;

            case "font-size":
                style.FontSize = propertyValue.ParseLength();
                break;

            case "font-weight":
                // 600 (semibold) counts as bold: emails use it for headings (e.g. the App
                // Store review email's "App Version") and browsers render it bold-ish.
                style.FontWeightBold = propertyValue is "bold" or "600" or "700" or "800" or "900";
                style.FontWeightBoldSet = true;
                break;

            case "font-style":
                style.FontStyleItalic = propertyValue == "italic";
                break;

            case "color":
                style.Color = propertyValue.ConvertColorToHex();
                break;

            case "background-color":
                style.BackgroundColor = propertyValue.ConvertColorToHex();
                break;

            case "background":
                ApplyBackgroundShorthand(style, propertyValue);
                break;

            case "text-decoration":
                style.TextDecorationSet = true;
                style.TextDecoration = propertyValue switch
                {
                    "underline" => TextDecoration.Underline,
                    "line-through" => TextDecoration.LineThrough,
                    "blink" => TextDecoration.Blink,
                    _ => TextDecoration.None
                };
                break;

            case "text-align":
                // 'inherit' (and unknown values) leave the element without its own
                // declaration: text-align inherits by default, so 'inherit' is a no-op here.
                var alignment = propertyValue switch
                {
                    "right" => TextAlignment.Right,
                    "center" => TextAlignment.Center,
                    "justify" => TextAlignment.Justify,
                    "left" => TextAlignment.Left,
                    _ => (TextAlignment?)null
                };
                if (alignment is { } resolved)
                {
                    style.TextAlign = resolved;
                    style.TextAlignSet = true;
                }
                break;

            case "text-transform":
                style.TextTransform = propertyValue;
                break;

            case "text-indent":
                style.TextIndentSet = true;
                style.TextIndent = propertyValue.ParseLength();
                break;

            case "letter-spacing":
                // 'normal' and any unparseable value resolve to 0 through ParseLength.
                style.LetterSpacingSet = true;
                style.LetterSpacing = propertyValue.ParseLength();
                break;

            case "line-height":
                // Kept raw: the layout resolves number/px/% against the node's font size.
                style.LineHeight = propertyValue;
                break;

            case "margin-top":
                style.MarginTopSet = true;
                style.MarginTop = propertyValue.ParseLength();
                break;

            case "margin-right":
                style.MarginRightSet = true;
                style.MarginRight = propertyValue.ParseLength();
                style.MarginRightAuto = propertyValue.Equals("auto", StringComparison.OrdinalIgnoreCase);
                break;

            case "margin-bottom":
                style.MarginBottomSet = true;
                style.MarginBottom = propertyValue.ParseLength();
                break;

            case "margin-left":
                style.MarginLeftSet = true;
                style.MarginLeft = propertyValue.ParseLength();
                style.MarginLeftAuto = propertyValue.Equals("auto", StringComparison.OrdinalIgnoreCase);
                break;

            case "padding":
                ApplyBoxShorthand(style, propertyValue, isPadding: true);
                break;

            case "margin":
                ApplyBoxShorthand(style, propertyValue, isPadding: false);
                break;

            case "padding-top":
                style.PaddingTopSet = true;
                style.PaddingTop = propertyValue.ParseLength();
                break;

            case "padding-right":
                style.PaddingRightSet = true;
                style.PaddingRight = propertyValue.ParseLength();
                break;

            case "padding-bottom":
                style.PaddingBottomSet = true;
                style.PaddingBottom = propertyValue.ParseLength();
                break;

            case "padding-left":
                style.PaddingLeftSet = true;
                style.PaddingLeft = propertyValue.ParseLength();
                break;

            case "width":
                if (propertyValue.EndsWith("%", StringComparison.OrdinalIgnoreCase))
                {
                    // Percentage widths are resolved by the layout engine against the
                    // available width; they win over an earlier fixed width in the same
                    // declaration list (the last declaration is the one that counts).
                    if (TryParsePercentage(propertyValue, out var percent))
                        style.WidthPercent = Math.Clamp(percent, 0, 100);
                }
                else if (propertyValue != "auto")
                {
                    style.WidthSet = true;
                    style.Width = propertyValue.ParseLength();
                    style.WidthPercent = null;
                }
                break;

            case "height":
                if (propertyValue != "auto" && !propertyValue.EndsWith("%", StringComparison.OrdinalIgnoreCase))
                {
                    style.HeightSet = true;
                    style.Height = propertyValue.ParseLength();
                }
                break;

            case "border":
                ApplyBorderShorthand(style, propertyValue, allSides: true);
                break;

            case "border-top":
                ApplyBorderShorthand(style, propertyValue, allSides: false, top: true);
                break;

            case "border-right":
                ApplyBorderShorthand(style, propertyValue, allSides: false, right: true);
                break;

            case "border-bottom":
                ApplyBorderShorthand(style, propertyValue, allSides: false, bottom: true);
                break;

            case "border-left":
                ApplyBorderShorthand(style, propertyValue, allSides: false, left: true);
                break;

            case "border-top-width":
                style.BorderTopWidthSet = true;
                style.BorderTopWidth = propertyValue.ParseLength();
                break;

            case "border-right-width":
                style.BorderRightWidthSet = true;
                style.BorderRightWidth = propertyValue.ParseLength();
                break;

            case "border-bottom-width":
                style.BorderBottomWidthSet = true;
                style.BorderBottomWidth = propertyValue.ParseLength();
                break;

            case "border-left-width":
                style.BorderLeftWidthSet = true;
                style.BorderLeftWidth = propertyValue.ParseLength();
                break;

            case "border-top-color":
                style.BorderTopColor = propertyValue.ConvertColorToHex();
                break;

            case "border-right-color":
                style.BorderRightColor = propertyValue.ConvertColorToHex();
                break;

            case "border-bottom-color":
                style.BorderBottomColor = propertyValue.ConvertColorToHex();
                break;

            case "border-left-color":
                style.BorderLeftColor = propertyValue.ConvertColorToHex();
                break;

            case "border-radius":
                // One to four values in top-left/top-right/bottom-right/bottom-left
                // order; the first value is applied uniformly, which is what CTA pill
                // buttons use ("border-radius:25px"). Percentages resolve to 0.
                var radiusParts = propertyValue.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                style.CornerRadius = radiusParts.Length > 0 ? radiusParts[0].ParseLength() : 0;
                break;

            case "display":
                style.Display = propertyValue;
                break;

            case "position":
                style.Position = propertyValue;
                break;

            case "float":
                style.Float = propertyValue.ToLowerInvariant() switch
                {
                    "left" => CssFloat.Left,
                    "right" => CssFloat.Right,
                    _ => CssFloat.None
                };
                break;

            case "list-style-type":
                style.ListStyleType = propertyValue;
                break;

            case "list-style-position":
                style.ListStylePositionSet = true;
                style.ListStylePosition = propertyValue;
                break;

            case "vertical-align":
                style.VerticalAlign = propertyValue switch
                {
                    "sub" => VerticalAlign.Sub,
                    "super" => VerticalAlign.Super,
                    "top" => VerticalAlign.Top,
                    "text-top" => VerticalAlign.TextTop,
                    "middle" => VerticalAlign.Middle,
                    "bottom" => VerticalAlign.Bottom,
                    "text-bottom" => VerticalAlign.TextBottom,
                    _ => VerticalAlign.Baseline
                };
                break;

            case "white-space":
                style.WhiteSpace = propertyValue;
                break;
        }
    }

    /// <summary>
    /// Removes the trailing '!important' modifier from a CSS property value.
    /// Email HTML frequently uses inline styles such as <c>width: 480px !important</c>;
    /// the length/color parsers only understand the plain value, so the modifier has to
    /// be stripped first or the property is silently dropped (width 0, null color, ...).
    /// </summary>
    private static string StripImportant(string value)
    {
        var index = value.IndexOf("!", StringComparison.Ordinal);
        if (index < 0)
            return value;

        var stripped = value[..index].TrimEnd();
        return string.IsNullOrEmpty(stripped) ? value : stripped;
    }

    /// <summary>
    /// Applies the CSS <c>padding</c>/<c>margin</c> shorthand (one to four values in
    /// top/right/bottom/left order) to the style. Longhand properties written after the
    /// shorthand in the same style attribute win, as they are parsed in order.
    /// </summary>
    private static void ApplyBoxShorthand(HtmlStyle style, string value, bool isPadding)
    {
        var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
            return;

        var top = parts[0];
        var right = parts.Length >= 2 ? parts[1] : top;
        var bottom = parts.Length >= 3 ? parts[2] : top;
        var left = parts.Length >= 4 ? parts[3] : right;

        if (isPadding)
        {
            style.PaddingTopSet = true; style.PaddingTop = top.ParseLength();
            style.PaddingRightSet = true; style.PaddingRight = right.ParseLength();
            style.PaddingBottomSet = true; style.PaddingBottom = bottom.ParseLength();
            style.PaddingLeftSet = true; style.PaddingLeft = left.ParseLength();
        }
        else
        {
            style.MarginTopSet = true; style.MarginTop = top.ParseLength();
            style.MarginRightSet = true; style.MarginRight = right.ParseLength();
            style.MarginBottomSet = true; style.MarginBottom = bottom.ParseLength();
            style.MarginLeftSet = true; style.MarginLeft = left.ParseLength();
            style.MarginLeftAuto = left.Equals("auto", StringComparison.OrdinalIgnoreCase);
            style.MarginRightAuto = right.Equals("auto", StringComparison.OrdinalIgnoreCase);
        }
    }

    private static bool TryParsePercentage(string value, out double percent)
    {
        var number = value.TrimEnd('%').Trim();
        return double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out percent);
    }

    /// <summary>
    /// Applies the CSS 'background' shorthand: only a plain colour is understood
    /// (images, gradients and other keywords are treated as unavailable). Marketing
    /// emails spell their section fills as <c>background:#fff8e1</c>, which the
    /// 'background-color' longhand alone never sees. Declarations are applied in
    /// order, so a later 'background-color' still wins over an earlier shorthand.
    /// </summary>
    private static void ApplyBackgroundShorthand(HtmlStyle style, string value)
    {
        var tokens = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var token in tokens)
        {
            if (token.ConvertColorToHex() is { } color)
            {
                style.BackgroundColor = color;
                break;
            }
        }
    }

    /// <summary>
    /// Applies the CSS border shorthand (<c>border: 1px solid #ccc</c>, <c>border-top: ...</c>)
    /// in free token order: a token starting with a digit sets the width, a color token sets
    /// the color, border-style keywords (solid, dashed, ...) are accepted, and 'none' zeroes
    /// the width. Marketing emails draw their section rules with
    /// <c>border-top/bottom: 1px solid #C6C6C6</c>, which the longhands alone never see.
    /// </summary>
    private static void ApplyBorderShorthand(HtmlStyle style, string value, bool allSides, bool top = false, bool right = false, bool bottom = false, bool left = false)
    {
        var tokens = value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0)
            return;

        var width = 0.0;
        string? color = null;
        var sawWidth = false;

        foreach (var token in tokens)
        {
            if (token.Equals("none", StringComparison.OrdinalIgnoreCase) ||
                token.Equals("hidden", StringComparison.OrdinalIgnoreCase))
            {
                sawWidth = true;
                width = 0;
            }
            else if (token is "solid" or "dashed" or "dotted" or "double" or "groove" or "ridge" or "inset" or "outset")
            {
                // Border-style keyword: the border is visible; the width comes from a width
                // token (emails always spell one out).
            }
            else if (token.Length > 0 && (char.IsDigit(token[0]) || token[0] == '.'))
            {
                sawWidth = true;
                width = token.ParseLength();
            }
            else
            {
                color = token.ConvertColorToHex() ?? color;
            }
        }

        if (!sawWidth)
            return;

        void SetAll()
        {
            style.BorderTopWidthSet = true; style.BorderTopWidth = width;
            style.BorderRightWidthSet = true; style.BorderRightWidth = width;
            style.BorderBottomWidthSet = true; style.BorderBottomWidth = width;
            style.BorderLeftWidthSet = true; style.BorderLeftWidth = width;
            if (color is not null)
            {
                style.BorderTopColor = color; style.BorderRightColor = color;
                style.BorderBottomColor = color; style.BorderLeftColor = color;
            }
        }

        if (allSides)
        {
            SetAll();
            return;
        }

        if (top)
        {
            style.BorderTopWidthSet = true; style.BorderTopWidth = width;
            if (color is not null) style.BorderTopColor = color;
        }
        if (right)
        {
            style.BorderRightWidthSet = true; style.BorderRightWidth = width;
            if (color is not null) style.BorderRightColor = color;
        }
        if (bottom)
        {
            style.BorderBottomWidthSet = true; style.BorderBottomWidth = width;
            if (color is not null) style.BorderBottomColor = color;
        }
        if (left)
        {
            style.BorderLeftWidthSet = true; style.BorderLeftWidth = width;
            if (color is not null) style.BorderLeftColor = color;
        }
    }
}