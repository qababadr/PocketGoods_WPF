using System.Globalization;
using System.Windows.Data;

namespace ProductFeature.Util.Converter;

public class InWishlistToIconConverter : IValueConverter
{
    public required string InWishlistIcon { get; set; }
    public required string NotInWishlistIcon { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool inWishlist = (bool)value;
        return inWishlist ? InWishlistIcon : NotInWishlistIcon;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
