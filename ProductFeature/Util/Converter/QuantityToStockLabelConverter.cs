using System.Globalization;
using System.Windows.Data;

namespace ProductFeature.Util.Converter;

public class QuantityToStockLabelConverter : IValueConverter
{
    public string InStockLabel { get; set; } = "In Stock";
    public string OutOfStockLabel { get; set; } = "Out of Stock";
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int quantity)
            return quantity > 0 ? InStockLabel : OutOfStockLabel;
        else
            return "";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
