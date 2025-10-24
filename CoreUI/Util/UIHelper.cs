using System.Text;

namespace CoreUI.Util;

public class UIHelper
{
    public static string StringToColor(string input)
    {
        int hash = 0;
        foreach (char c in input)
        {
            hash = c + ((hash << 5) - hash);
        }
        StringBuilder colorBuilder = new("#");

        for (int i = 0; i < 3; i++)
        {
            int value = (hash >> (i * 8)) & 0xFF;
            colorBuilder.Append(value.ToString("X2"));
        }
        return colorBuilder.ToString();
    }

    public static string StringAvatar(string name)
    {
        char[] separator = [' '];

        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        var nameParts = name
            .Trim()
            .Split(separator, StringSplitOptions.RemoveEmptyEntries);

        if (nameParts.Length == 0)
        {
            return string.Empty;
        }

        if (nameParts.Length == 1)
        {
            return nameParts[0][0].ToString().ToUpper();
        }

        return $"{nameParts[0][0]}{nameParts[1][0]}".ToUpper();
    }

    public static string Capitalize(string s)
        => System
        .Globalization
        .CultureInfo
        .CurrentCulture
        .TextInfo
        .ToTitleCase(s.ToLower());
}