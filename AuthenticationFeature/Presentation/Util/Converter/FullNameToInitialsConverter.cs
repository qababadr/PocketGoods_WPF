using CoreUI.Util;
using System.Globalization;
using System.Windows.Data;

namespace AuthenticationFeature.Presentation.Util.Converter;

internal class FullNameToInitialsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string fullName)
            return UIHelper.StringAvatar(fullName);

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
