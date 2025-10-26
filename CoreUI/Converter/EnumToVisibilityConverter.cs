using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CoreUI.Converter;

public class EnumToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null || parameter == null)
            return Visibility.Collapsed;

        string? enumValue = value.ToString();
        string? targetValue = parameter.ToString();

        if (enumValue == null || targetValue == null) return Visibility.Collapsed;

        if (enumValue.Equals(targetValue, StringComparison.InvariantCultureIgnoreCase))
        {
            return Visibility.Visible;
        }
        else
        {
            return Visibility.Collapsed;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}