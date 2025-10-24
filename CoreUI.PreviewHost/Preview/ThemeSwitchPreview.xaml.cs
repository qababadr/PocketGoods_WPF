using CoreUI.PreviewHost.Common;
using System.Windows;

namespace CoreUI.PreviewHost.Preview;

/// <summary>
/// Interaction logic for ThemeSwitchPreview.xaml
/// </summary>
public partial class ThemeSwitchPreview : Window
{
    private readonly CoreUIPreviewViewModel _viewModel = new();
    public ThemeSwitchPreview()
    {
        InitializeComponent();
        DataContext = _viewModel;
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _viewModel.SwitchThemeCommand.Execute(null);
    }
}
