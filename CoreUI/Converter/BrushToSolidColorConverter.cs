using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CoreUI.Converter;

public class BrushToSolidColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is SolidColorBrush brush)
            return brush.Color;

        throw new InvalidOperationException("Value must be a SolidColorBrush.");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
