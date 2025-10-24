using Core.DI.Container;
using CoreUI.Component.Snackbar;
using System.Windows;

namespace CoreUI.PreviewHost.Preview.SnackbarPreview;

/// <summary>
/// Interaction logic for SnackbarPreview.xaml
/// </summary>
public partial class SnackbarPreview : Window
{
    private readonly SnackbarController? snackbarController;
    public SnackbarPreview()
    {
        InitializeComponent();
        snackbarController = AppContainer
            .Shared
            .Resolve<SnackbarController>();

        DataContext = snackbarController;
    }

    private void ShowSuccessSnackbar(object sender, RoutedEventArgs e)
    {
        snackbarController?
            .SetSeverity(SnackbarSeverity.Success)
            .SetMessage("This is a success snackbar message.")
            .Show(
                messageComponent: new SnackbarContent
                {
                    State = snackbarController.State,
                    CloseCommand = snackbarController.CloseCommand
                }
            );
    }

    private void ShowErrorSnackbar(object sender, RoutedEventArgs e)
    {
        snackbarController?
            .SetSeverity(SnackbarSeverity.Error)
            .SetMessage("This is an error snackbar message.")
            .Show(
                messageComponent: new SnackbarContent
                {
                    State = snackbarController.State,
                    CloseCommand = snackbarController.CloseCommand
                }
            );
    }
}
