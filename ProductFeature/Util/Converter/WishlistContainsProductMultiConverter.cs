using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;

namespace ProductFeature.Util.Converter;

public class WishlistContainsProductMultiConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values[0] is ObservableCollection<long> wishlist && values[1] is long productId)
        {
            return wishlist.Contains(productId);
        }

        return false;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
