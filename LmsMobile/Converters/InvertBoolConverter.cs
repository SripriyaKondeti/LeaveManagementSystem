using System.Globalization;

namespace LmsMobile.Converters;

// true -> false, false -> true. Used to show a value only while its field is not being edited.
public class InvertBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not true;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not true;
}
