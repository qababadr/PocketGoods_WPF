using CoreUI.Util;
using Features.PreviewHost.Common;
using ProductFeature.Presentation.Screen;
using System.Windows;
using System.Windows.Data;

namespace Features.PreviewHost.Preview;

/// <summary>
/// Interaction logic for ProductDetailScreenPreview.xaml
/// </summary>
public partial class ProductDetailScreenPreview : Window
{
    private readonly PreviewViewModel _viewModel = new();

    public ProductDetailScreenPreview()
    {
        InitializeComponent();

        ProductDetailScreen screen = new(_viewModel.product.Id)
        {
            DataContext = _viewModel,
            ToggleWishlistCommandParameter = _viewModel.product.Id,
        };

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductDetailScreen.StateProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.PState),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductDetailScreen.ToggleWishlistCommandProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.ToggleWishlistCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductDetailScreen.AuthenticatedUserProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.AuthenticatedUser),
            mode: BindingMode.OneWay
        );

        screen.Mounted += (_, productId) =>
        {
            _viewModel.OnProductEvent(
                new LoadProduct(
                    productId,
                    OnError: (exp) =>
                    {
                        if (exp != null)
                        {
                            MessageBox.Show(
                                $"Failed to load product: {exp.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error
                            );
                        }
                    }
                )
            );
        };

        screen.BreadcrumbItemClickTriggered += (_, navigationData) =>
        {
            MessageBox.Show(
                $"You have clicked: {navigationData.Data}",
                "Info",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        };

        MainFrame.Navigate(screen);
    }
}
