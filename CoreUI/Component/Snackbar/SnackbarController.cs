using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;

namespace CoreUI.Component.Snackbar;

public partial class SnackbarController : ObservableObject
{
    [ObservableProperty]
    private SnackbarState _state = SnackbarState.Empty;

    [ObservableProperty]
    private SnackbarMessageQueue _messageQueue = new();

    [RelayCommand]
    private void OnClose()
    {
        State = State with { IsVisible = false };
        MessageQueue.Clear();
    }

    public SnackbarController SetMessage(string message)
    {
        State = State with { Message = message };
        return this;
    }

    public SnackbarController SetSeverity(SnackbarSeverity severity)
    {
        switch (severity)
        {
            case SnackbarSeverity.Info:
                State = State with
                {
                    Severity = severity,
                    BackgroundBrush = SnackbarBackgroundBrush.Info,
                    IconName = SnackbarIconResource.InfoIcon,
                };
                break;
            case SnackbarSeverity.Success:
                State = State with
                {
                    Severity = severity,
                    BackgroundBrush = SnackbarBackgroundBrush.Success,
                    IconName = SnackbarIconResource.SuccessIcon,
                };
                break;
            case SnackbarSeverity.Error:
                State = State with
                {
                    Severity = severity,
                    BackgroundBrush = SnackbarBackgroundBrush.Error,
                    IconName = SnackbarIconResource.ErrorIcon,
                };
                break;
            case SnackbarSeverity.Warning:
                State = State with
                {
                    Severity = severity,
                    BackgroundBrush = SnackbarBackgroundBrush.Warning,
                    IconName = SnackbarIconResource.WarningIcon,
                };
                break;
        }
        return this;
    }

    public SnackbarController Show(
        object messageComponent,
        double duration = SnackbarDuration.Short
    )
    {
        State = State with { IsVisible = true };
        MessageQueue.Enqueue(
            messageComponent,
            null,
            null,
            null,
            false,
            true,
            TimeSpan.FromSeconds(duration)
        );
        return this;
    }
}
