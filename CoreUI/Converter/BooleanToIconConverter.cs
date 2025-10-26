using System.Globalization;
using System.Windows.Data;

namespace CoreUI.Converter;

public class BooleanToIconConverter : IValueConverter
{
    public required string TrueIcon { get; set; }
    public required string FalseIcon { get; set; }
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isTrue)
        {
            return isTrue ? TrueIcon : FalseIcon;
        }
        return TrueIcon;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
