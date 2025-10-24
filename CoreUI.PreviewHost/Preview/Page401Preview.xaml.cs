using CoreUI.Component;
using System.Windows;

namespace CoreUI.PreviewHost.Preview;

/// <summary>
/// Interaction logic for Page401Preview.xaml
/// </summary>
public partial class Page401Preview : Window
{
    public Page401Preview()
    {
        InitializeComponent();
        Page401 screen = new();

        screen.OnReturnHomeClick += OnReturnHomeClick;
        MainFrame.Navigate(screen);
    }

    private void OnReturnHomeClick(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Return Home button clicked!",
            "Page 401 Preview",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }
}
