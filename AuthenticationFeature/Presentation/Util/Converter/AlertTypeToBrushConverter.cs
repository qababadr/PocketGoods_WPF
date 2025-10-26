using AuthenticationFeature.Presentation.Component.Auth.Register;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AuthenticationFeature.Presentation.Util.Converter;

internal class AlertTypeToBrushConverter : IValueConverter
{
    internal required Brush SuccessBrush { get; set; }
    internal required Brush ErrorBrush { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is RegisterAlertType alertType)
        {
            return alertType == RegisterAlertType.Error ? ErrorBrush : SuccessBrush;
        }
        return Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
