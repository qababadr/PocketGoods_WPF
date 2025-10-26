using AuthenticationFeature.Presentation.Component.Auth.Register;
using CoreUI.Assets.Images;
using System.Globalization;
using System.Windows.Data;

namespace AuthenticationFeature.Presentation.Util.Converter;

internal class AlertTypeToIconConverter : IValueConverter
{
    internal required string SuccessIcon { get; set; }
    internal required string ErrorIcon { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is RegisterAlertType alertType)
        {
            return alertType == RegisterAlertType.Error ? ErrorIcon : SuccessIcon;
        }
        return ImageResources.Information;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
