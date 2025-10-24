using CoreUI.PreviewHost.Preview;
using CoreUI.PreviewHost.Preview.DialogPreview;
using CoreUI.PreviewHost.Preview.SnackbarPreview;
using System.Windows;

namespace CoreUI.PreviewHost;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenDialogPreview(object sender, RoutedEventArgs e)
    {
        new FormDialogPreview().Show();
    }

    private void OpenSnackbarPreview(object sender, RoutedEventArgs e)
    {
        new SnackbarPreview().Show();
    }

    private void OpenAsyncImagePreview(object sender, RoutedEventArgs e)
    {
        new AsyncImagePreview().Show();
    }

    private void OpenBreadcrumbPreview(object sender, RoutedEventArgs e)
    {
        new BreadcrumbPreview().Show();
    }

    private void OpenHeaderPreview(object sender, RoutedEventArgs e)
    {
        new HeaderPreview().Show();
    }

    private void OpenCarouselPreview(object sender, RoutedEventArgs e)
    {
        new CarouselPreview().Show();
    }

    private void OpenPage401Preview(object sender, RoutedEventArgs e)
    {
        new Page401Preview().Show();
    }

    private void OpenPage404Preview(object sender, RoutedEventArgs e)
    {
        new Page404Preview().Show();
    }

    private void OpenWarningMessagePreview(object sender, RoutedEventArgs e)
    {
        new WarningMessagePreview().Show();
    }

    private void OpenPaginationPreview(object sender, RoutedEventArgs e)
    {
        new PaginationPreview().Show();
    }

    private void OpenSkeletonPreview(object sender, RoutedEventArgs e)
    {
        new SkeletonPreview().Show();
    }

    private void OpenThemeSwitchPreview(object sender, RoutedEventArgs e)
    {
        new ThemeSwitchPreview().Show();
    }
}