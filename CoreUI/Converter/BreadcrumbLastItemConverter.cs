using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace CoreUI.Converter;

public class BreadcrumbLastItemConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2
            && values[0] != null
            && values[1] is IList collection)
        {
            var item = values[0];
            return collection.IndexOf(item) == collection.Count - 1;
        }
        return false;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
