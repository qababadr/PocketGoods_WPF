using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;

namespace ProductFeature.Util.Converter;

public class InWishlistToLabelMultiConverter : IMultiValueConverter
{
    public required string InWishlistLabel { get; set; }
    public required string NotInWishlistLabel { get; set; }

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        bool inWishlist = false;
        if (values[0] is ObservableCollection<long> wishlist && values[1] is long productId)
            inWishlist = wishlist.Contains(productId);

        return inWishlist ? NotInWishlistLabel : InWishlistLabel;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
