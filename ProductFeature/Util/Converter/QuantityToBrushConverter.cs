using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ProductFeature.Util.Converter;

public class QuantityToBrushConverter : IValueConverter
{
    public Brush OutOfStockBrush { get; set; } = Brushes.Red;
    public Brush InStockBrush { get; set; } = Brushes.Green;
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int quantity)
            return quantity > 0 ? InStockBrush : OutOfStockBrush;

        return Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
