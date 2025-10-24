using CoreUI.Theme;
using System.Windows.Media;

namespace CoreUI.Component.Snackbar;

public static class SnackbarBackgroundBrush
{
    public static Brush Success
        => ThemeSwitcher.GetBrushFromTheme("MaterialDesign.Brush.Success");

    public static Brush Info
        => ThemeSwitcher.GetBrushFromTheme("MaterialDesign.Brush.Info");

    public static Brush Warning
        => ThemeSwitcher.GetBrushFromTheme("MaterialDesign.Brush.Warning");

    public static Brush Error
        => ThemeSwitcher.GetBrushFromTheme("MaterialDesign.Brush.Error");
}
