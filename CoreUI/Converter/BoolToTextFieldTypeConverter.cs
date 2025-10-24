using CoreUI.Component;
using System.Globalization;
using System.Windows.Data;

namespace CoreUI.Converter;

public class BoolToTextFieldTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isNotSecure)
        {
            return isNotSecure ? TextFieldType.Noraml : TextFieldType.Password;
        }
        return TextFieldType.Noraml;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
