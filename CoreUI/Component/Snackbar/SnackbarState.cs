using System.Windows.Media;

namespace CoreUI.Component.Snackbar;

public record SnackbarState
{
    public string Message { get; init; } = "";
    public SnackbarSeverity Severity { get; init; } = SnackbarSeverity.Info;
    public bool IsVisible { get; init; } = false;
    public Brush BackgroundBrush { get; init; } = SnackbarBackgroundBrush.Info;
    public string IconName { get; init; } = SnackbarIconResource.InfoIcon;
    public static SnackbarState Empty => new();
}

