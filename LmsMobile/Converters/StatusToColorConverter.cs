using System.Globalization;

namespace LmsMobile.Converters;

public class StatusToColorConverter : IValueConverter
{
    // All colours keep white text at WCAG AA contrast (4.5:1 or better).
    public static Color ColorFor(string? status) => status switch
    {
        "Approved" => Color.FromArgb("#2E7D32"),
        "Rejected" => Color.FromArgb("#C62828"),
        "Inactive" => Color.FromArgb("#616161"),
        "Withdrawn" => Color.FromArgb("#616161"),
        "Active" => Color.FromArgb("#2E7D32"),
        _ => Color.FromArgb("#A15C00") // Pending
    };

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        ColorFor(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
