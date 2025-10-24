using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CoreUI.Converter;

public class BoolToColorConverter : IValueConverter
{
    public Brush TrueBrush { get; set; } = Brushes.Gray;
    public Brush FalseBrush { get; set; } = Brushes.Red;
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var brush = (value is bool b && b) ? FalseBrush : TrueBrush;

        if (brush is SolidColorBrush solidColor)
            return solidColor.Color;

        return Colors.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
