using CoreUI.Component.Snackbar;

namespace PocketGoods.Util;

public static class ViewHelperExtension
{
    public static void TryShowSnackbar(
        this SnackbarController? snackbarController,
        SnackbarSeverity severity,
        string message
    )
    {
        if (snackbarController == null)
            return;

        snackbarController
            .SetSeverity(severity)
            .SetMessage(message)
            .Show(
            messageComponent: new SnackbarContent
            {
                State = snackbarController.State,
                CloseCommand = snackbarController.CloseCommand
            },
            duration: SnackbarDuration.Short
        );
    }
}
