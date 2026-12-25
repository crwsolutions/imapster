namespace Imapster.Converters;

/// <summary>Extracts the initial letter shown in the sender avatar.</summary>
public class AvatarInitialConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var name = value?.ToString();
        return string.IsNullOrWhiteSpace(name) ? "?" : name.Trim()[0].ToString().ToUpperInvariant();
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}

/// <summary>Picks a deterministic avatar background color from the sender name.</summary>
public class AvatarBrushConverter : IValueConverter
{
    private static readonly Color[] Palette =
    [
        Color.FromArgb("#0E7490"), // cyan
        Color.FromArgb("#B45309"), // amber
        Color.FromArgb("#15803D"), // green
        Color.FromArgb("#7E22CE"), // purple
        Color.FromArgb("#BE123C"), // rose
        Color.FromArgb("#1D4ED8"), // blue
        Color.FromArgb("#0F766E"), // teal
        Color.FromArgb("#A16207"), // yellow-brown
    ];

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var name = value?.ToString();
        if (string.IsNullOrWhiteSpace(name))
        {
            return new SolidColorBrush(Palette[0]);
        }

        var index = Math.Abs(name.GetHashCode()) % Palette.Length;
        return new SolidColorBrush(Palette[index]);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}