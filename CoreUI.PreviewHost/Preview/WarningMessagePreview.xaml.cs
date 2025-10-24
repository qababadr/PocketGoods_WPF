using CoreUI.PreviewHost.Common;
using System.Windows;
using System.Windows.Input;

namespace CoreUI.PreviewHost.Preview;

/// <summary>
/// Interaction logic for WarningMessagePreview.xaml
/// </summary>
public partial class WarningMessagePreview : Window
{
    private readonly CoreUIPreviewViewModel _viewModel = new();
    public WarningMessagePreview()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    private void WarningMessage_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        MessageBox.Show(
            "Warning message component clicked!",
            "Warning Message",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.ToggleVisible();
    }
}
