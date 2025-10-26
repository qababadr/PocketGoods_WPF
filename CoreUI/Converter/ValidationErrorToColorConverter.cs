using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CoreUI.Converter;

public class ValidationErrorToColorConverter : IMultiValueConverter
{
    public required Brush ErrorBrush { get; set; }
    public required Brush DefaultBrush { get; set; }

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        bool hasError = values[0] != null;
        bool shouldValidation = values[1] is bool a && a;

        var brush = DefaultBrush;

        if (hasError && shouldValidation)
            brush = ErrorBrush;

        if (brush is SolidColorBrush solidBrush)
            return solidBrush.Color;

        return Colors.Transparent;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
