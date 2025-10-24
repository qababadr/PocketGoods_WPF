using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CoreUI.Converter;

public class PaginationButtonForegroundConverter : IMultiValueConverter
{

    private Brush _cachedSelectedBrush;
    public Brush SelectedBrush
    {
        get => _cachedSelectedBrush;
        set
        {
            if (_cachedSelectedBrush != value)
                _cachedSelectedBrush = value;
        }
    }

    private Brush _cachedIdleBrush;
    public Brush IdleBrush
    {
        get => _cachedIdleBrush;
        set
        {
            if (_cachedIdleBrush != value)
                _cachedIdleBrush = value;
        }
    }


    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 4)
            return Brushes.Transparent;

        var pageStr = values[0] as string;
        var currentPageObj = values[1];
        var selectedBrush = values[2] as Brush ?? Brushes.Blue;
        var idleBrush = values[3] as Brush ?? Brushes.Gray;

        if (string.IsNullOrEmpty(pageStr))
            return idleBrush;

        if (pageStr == ". . ." || pageStr == "...")
            return idleBrush;

        if (currentPageObj is not int currentPage)
            return idleBrush;

        if (int.TryParse(pageStr, out int pageNumber))
            return pageNumber == currentPage ? selectedBrush : idleBrush;

        return idleBrush;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
