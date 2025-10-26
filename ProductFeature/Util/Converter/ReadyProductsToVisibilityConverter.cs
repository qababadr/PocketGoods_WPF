using Core.Domain.Model;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ProductFeature.Util.Converter;

public class ReadyProductsToVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values == null || values.Length != 2)
            return Visibility.Collapsed;

        if (values[0] is not bool isPageLoading)
            return Visibility.Collapsed;

        if (values[1] is not ObservableCollection<ProductPreview> products || products == null)
            return Visibility.Collapsed;

        return (!isPageLoading && products.Count > 0) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object parameter,
        CultureInfo culture
    ) => throw new NotImplementedException();
}
