using MaterialDesignThemes.Wpf;
using System.Windows;
using System.Windows.Media;

namespace CoreUI.Theme;

public enum ThemeDictionary
{
    Light,
    Dark
}

public static class ThemeDictionaryExtension
{
    public static string Theme(this ThemeDictionary theme)
    {
        return theme switch
        {
            ThemeDictionary.Light => "Theme/Theme.Light.xaml",
            ThemeDictionary.Dark => "Theme/Theme.Dark.xaml",
            _ => "Theme/Theme.Light.xaml",
        };
    }
}

public static class ThemeSwitcher
{
    public static event EventHandler<ThemeDictionary>? ThemeChanged;
    public static void ApplyDarkTheme()
    {
        var paletteHelper = new PaletteHelper();
        var theme = paletteHelper.GetTheme();

        theme.SetBaseTheme(BaseTheme.Dark);

        paletteHelper.SetTheme(theme);

        LoadCustomTheme(ThemeDictionary.Dark.Theme());

        ThemeChanged?.Invoke(typeof(ThemeSwitcher), ThemeDictionary.Dark);
    }

    public static void ApplyLightTheme()
    {
        var paletteHelper = new PaletteHelper();
        var theme = paletteHelper.GetTheme();

        theme.SetBaseTheme(BaseTheme.Light);

        paletteHelper.SetTheme(theme);

        LoadCustomTheme(ThemeDictionary.Light.Theme());
        ThemeChanged?.Invoke(typeof(ThemeSwitcher), ThemeDictionary.Light);
    }

    public static ThemeDictionary GetCurrentTheme()
    {
        var paletteHelper = new PaletteHelper();
        var theme = paletteHelper.GetTheme();
        var baseTheme = theme.GetBaseTheme();

        return baseTheme == BaseTheme.Dark
            ? ThemeDictionary.Dark
            : ThemeDictionary.Light;
    }

    public static MaterialDesignThemes.Wpf.Theme GetMDTheme()
    {
        return new PaletteHelper().GetTheme();
    }

    private static void LoadCustomTheme(string relativeUriInCoreUI)
    {
        var packUri = new Uri(
            $"pack://application:,,,/CoreUI;component/{relativeUriInCoreUI}",
            UriKind.Absolute
        );

        var dict = new ResourceDictionary()
        {
            Source = packUri
        };

        var existingDict = Application
            .Current
            .Resources
            .MergedDictionaries
            .FirstOrDefault(d =>
                d.Source != null &&
                d.Source.OriginalString.StartsWith("pack://application:,,,/CoreUI;component/Theme/Theme.")
            );

        if (existingDict != null)
        {
            Application
                .Current
                .Resources
                .MergedDictionaries
                .Remove(existingDict);
        }

        Application
            .Current
            .Resources
            .MergedDictionaries
            .Add(dict);
    }

    public static Brush GetBrushFromTheme(
        string key,
        Brush? defaultBrush = null
    ) => (Brush)Application
        .Current
        .TryFindResource(key)
        ?? (defaultBrush ?? Brushes.Transparent);

    public static Color GetColorFromTheme(
        string key,
        Color? defaultColor = null
    )
    {
        var resource = Application.Current.TryFindResource(key);

        if (resource is Color color)
            return color;

        if (resource is SolidColorBrush brush)
            return brush.Color;

        return defaultColor ?? Colors.Transparent;
    }

    public static Color GetThemeBackgroundColor()
    {
        if (Application.Current.Resources["MaterialDesign.Background"] is SolidColorBrush bgBrush)
        {
            return bgBrush.Color;
        }
        return Colors.LightGray;
    }
}
