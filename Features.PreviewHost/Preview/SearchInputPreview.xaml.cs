using Core.Domain.Model;
using Features.PreviewHost.Common;
using System.Windows;

namespace Features.PreviewHost.Preview;

/// <summary>
/// Interaction logic for SearchInputPreview.xaml
/// </summary>
public partial class SearchInputPreview : Window
{
    private readonly PreviewViewModel _viewModel = new();
    public SearchInputPreview()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    private void SearchInput_Clear(object sender, EventArgs e)
    {
        _viewModel.Clear();
    }

    private void SearchInput_Search(object sender, string searchQuery)
    {
        MessageBox.Show(
            $"You searched for: {searchQuery}",
            "Search Triggered",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }

    private void SearchInput_SuggestedProductSelected(object sender, ProductPreview product)
    {
        MessageBox.Show(
            $"Navigating to product: {product.Title}",
            "Search Triggered",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }
}
