using Features.PreviewHost.AuthenticationFeaturePreview;
using Features.PreviewHost.Preview;
using Features.PreviewHost.Preview.AuthenticationFeaturePreview;
using Features.PreviewHost.Preview.WishlistFeature;
using System.Windows;

namespace Features.PreviewHost;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenProductsFragmentPreview(object sender, RoutedEventArgs e)
    {
        new ProductsFragmentPreview().Show();
    }

    private void OpenProductDetailScreenPreview(object sender, RoutedEventArgs e)
    {
        new ProductDetailScreenPreview().Show();
    }

    private void OpenSearchProductsResultScreenPreview(object sender, RoutedEventArgs e)
    {
        new ProductSearchResultScreenPreview().Show();
    }

    private void OpenSearchInputPreview(object sender, RoutedEventArgs e)
    {
        new SearchInputPreview().Show();
    }

    private void OpenUserMenuPreview(object sender, RoutedEventArgs e)
    {
        new UserMenuPreview().Show();
    }

    private void OpenLoginFormPreview(object sender, RoutedEventArgs e)
    {
        new LoginFormPreview().Show();
    }

    private void OpenRegisterFormPreview(object sender, RoutedEventArgs e)
    {
        new RegisterFormPreview().Show();
    }

    private void OpenToolbarPreview(object sender, RoutedEventArgs e)
    {
        new ToolbarPreview().Show();
    }

    private void OpenWishlistManagerScreenPreview(object sender, RoutedEventArgs e)
    {
        new WishlistManagerScreenPreview().Show();
    }
}