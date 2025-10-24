using System.Globalization;
using System.Windows.Data;

namespace CoreUI.Converter;

public class StringResourceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string format = parameter as string ?? string.Empty;
        return string.Format(culture, format, value);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
