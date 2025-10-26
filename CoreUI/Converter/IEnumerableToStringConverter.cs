using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace CoreUI.Converter;

public class IEnumerableToStringConverter : IValueConverter
{

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IEnumerable enumerable)
        {
            string separator = parameter as string ?? ", ";
            var items = enumerable.Cast<object>().Select(x => x?.ToString() ?? string.Empty);
            return string.Join(separator, items);
        }
        return string.Empty;
    }

    /// <summary>
    /// No need to convert back for this scenario.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}