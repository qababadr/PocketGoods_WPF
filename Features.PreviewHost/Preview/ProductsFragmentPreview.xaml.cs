using Features.PreviewHost.Common;
using System.Windows;

namespace Features.PreviewHost.Preview;

/// <summary>
/// Interaction logic for ProductsFragmentPreview.xaml
/// </summary>
public partial class ProductsFragmentPreview : Window
{
    public ProductsFragmentPreview()
    {
        InitializeComponent();
        DataContext = new PreviewViewModel();
    }

    private void OnLearnMoreClick(object sender, long e)
    {
        MessageBox.Show(
            $"View product details for product ID: {e}",
            "Info",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }
}
