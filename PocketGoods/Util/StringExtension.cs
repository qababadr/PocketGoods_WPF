namespace PocketGoods.Util;

public static class StringExtension
{
    public static long? ToLong(this string value)
        => long.TryParse(value, out var result) ? result : null;
}
