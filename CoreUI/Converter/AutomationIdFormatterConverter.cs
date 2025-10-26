namespace CoreUI.Converter;

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

public class AutomationIdFormatterConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values == null || values.Length != 2)
            return DependencyProperty.UnsetValue;

        var value = values[0];
        var format = values[1] as string;

        if (string.IsNullOrEmpty(format))
            return DependencyProperty.UnsetValue;

        string valueString = value switch
        {
            null => "null",
            string s => s,
            _ => value.ToString() ?? "null"
        };

        try
        {
            return string.Format(format, valueString);
        }
        catch (FormatException)
        {
            return DependencyProperty.UnsetValue;
        }
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

