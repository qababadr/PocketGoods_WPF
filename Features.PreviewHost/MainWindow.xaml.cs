using Features.PreviewHost.Preview;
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
}