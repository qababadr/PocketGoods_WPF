using System.Globalization;

namespace Core.Util.Extension;

public static class StringExtension
{
    public static DateTime? ToDate(this string value)
    {
        if (DateTime.TryParseExact(
            value,
            "dd-MM-yyyy",
             CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date
        ))
        {
            return date;
        }
        return null;
    }
}
