using CoreUI.Component;
using System.Windows;

namespace CoreUI.PreviewHost.Preview;

/// <summary>
/// Interaction logic for Page404Preview.xaml
/// </summary>
public partial class Page404Preview : Window
{
    public Page404Preview()
    {
        InitializeComponent();
        Page404 screen = new();

        screen.OnReturnHomeClick += OnReturnHomeClick;
        MainFrame.Navigate(screen);
    }

    private void OnReturnHomeClick(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Return Home button clicked!",
            "Page 404 Preview",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }
}
