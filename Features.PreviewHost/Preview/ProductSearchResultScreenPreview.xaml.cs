using CoreUI.Util;
using Features.PreviewHost.Common;
using ProductFeature.Presentation.Screen;
using System.Windows;
using System.Windows.Data;

namespace Features.PreviewHost.Preview;

/// <summary>
/// Interaction logic for ProductSearchResultScreenPreview.xaml
/// </summary>
public partial class ProductSearchResultScreenPreview : Window
{
    private readonly PreviewViewModel _viewModel = new();
    public ProductSearchResultScreenPreview()
    {
        InitializeComponent();

        _viewModel.SearchQuery = "s";

        ProductSearchResultScreen screen = new(_viewModel.SearchQuery)
        {
            DataContext = _viewModel
        };

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductSearchResultScreen.StateProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.PState),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductSearchResultScreen.AuthenticatedUserProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.AuthenticatedUser),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductSearchResultScreen.ToggleWishlistCommandProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.ToggleWishlistCommand),
            mode: BindingMode.OneWay
        );


        DataContext = _viewModel;

        screen.PaginationTriggerCommand = _viewModel.NextPageCommand;

        screen.Mounted += (s, productId) =>
        {
            _viewModel.OnProductEvent(new SearchProducts());
        };

        screen.BreadcrumbItemClickTriggered += (sender, breadcrumb) =>
        {
            MessageBox.Show(
                $"You clicked: {breadcrumb}",
                "Breadcrumb Clicked",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        };

        screen.LearnMoreClick += OnLearnMoreClick;

        MainFrame.Navigate(screen);
    }

    private void OnLearnMoreClick(object? sender, long e)
    {
        MessageBox.Show(
            $"View product details for product ID: {e}",
            "Info",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }
}
