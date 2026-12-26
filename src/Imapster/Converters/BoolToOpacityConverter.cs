namespace Imapster.Converters;

/// <summary>
/// Maps a boolean to an opacity: true stays fully opaque, false is dimmed.
/// Used to make disabled glyph buttons visibly distinct from enabled ones.
/// </summary>
public class BoolToOpacityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? 1.0 : 0.35;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}