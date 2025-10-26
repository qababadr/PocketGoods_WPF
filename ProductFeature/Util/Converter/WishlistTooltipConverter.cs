using CoreUI.Local;
using System.Globalization;
using System.Windows.Data;

namespace ProductFeature.Util.Converter;

public class WishlistTooltipConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool inWishlist = (bool)value;
        return inWishlist ? StringResource.LblRemoveFromWishlist : StringResource.LblAddToWishlist;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
