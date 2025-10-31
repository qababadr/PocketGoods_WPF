using Core.DI.Container;
using Core.Domain.Model;
using CoreUI.Component.Dialog;
using CoreUI.Component.Snackbar;
using CoreUI.Util;
using Features.PreviewHost.Common;
using System.Windows;
using System.Windows.Data;
using WishlistFeature.Presentation.Component;
using WishlistFeature.Presentation.Screen;

namespace Features.PreviewHost.Preview.WishlistFeature;

/// <summary>
/// Interaction logic for WishlistManagerScreenPreview.xaml
/// </summary>
public partial class WishlistManagerScreenPreview : Window
{
    private readonly PreviewViewModel _viewModel = new();
    private readonly SnackbarController? _snackbarController;
    public WishlistManagerScreenPreview()
    {
        InitializeComponent();

        _snackbarController = AppContainer
            .Shared
            .Resolve<SnackbarController>();

        Snackbar.DataContext = _snackbarController;

        _viewModel.OnWishlistItemDeleteSuccess += (string _) =>
        {
            DialogController.TryClose(UIConstants.AppDialogHost);

            ShowSnackbar(
                SnackbarSeverity.Success,
                "The item has been deleted successfully"
            );
        };

        Loaded += (s, e) =>
        {
            _viewModel.OnWishlistEvent(new GetWishlistItems(() =>
            {
                ShowSnackbar(
                    SnackbarSeverity.Error,
                    "An error occurred while getting data"
                );
            }));
        };

        WishlistManagerScreen screen = new() { DataContext = _viewModel };

        BindingMaker.Bind(
            target: screen,
            targetProp: WishlistManagerScreen.StateProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.WishlistManagerState),
            mode: BindingMode.OneWay
        );

        screen.DeleteClick += OnDeleteClick;
        screen.ProductClick += OnProductClick;
        screen.BreadcrumbItemClickTriggered += OnBreadcrumbItemClickTriggered;

        MainFrame.Navigate(screen);
    }

    private void OnBreadcrumbItemClickTriggered(object? sender, string breadcrumb)
    {
        MessageBox.Show(
            $"You clicked: {breadcrumb}",
            "Breadcrumb Clicked",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }

    private void OnProductClick(object? sender, NavigationData<long> navigationData)
    {
        MessageBox.Show(
            $"Navigating to product detail of id {navigationData.Data}",
            "Breadcrumb Clicked",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }

    private async void OnDeleteClick(object? sender, WishlistItem wishlistItem)
    {
        _viewModel.OnWishlistEvent(new SetSelectedWishlistItem(wishlistItem));

        DeleteWishlistItemDialogContent confirmDialog = new()
        {
            DataContext = _viewModel,
            ProductTitle = wishlistItem.ProductDetail?.Title ?? "",
        };

        BindingMaker.Bind(
            target: confirmDialog,
            targetProp: DeleteWishlistItemDialogContent.DeleteCommandProperty,
            source: _viewModel,
            sourcePropName: nameof(_viewModel.DeleteWishlistItemCommand),
            mode: BindingMode.OneWay
        );

        confirmDialog.CloseDialogClick += (s, e) =>
        {
            DialogController.TryClose(UIConstants.AppDialogHost);
        };

        await DialogController.ShowDialog(
            confirmDialog,
            UIConstants.AppDialogHost
        );
    }

    private void ShowSnackbar(SnackbarSeverity severity, string message)
    {
        _snackbarController
            ?.SetSeverity(severity)
            .SetMessage(message)
            .Show(
                messageComponent: new SnackbarContent
                {
                    State = _snackbarController.State,
                    CloseCommand = _snackbarController.CloseCommand,
                },
                duration: SnackbarDuration.Short
            );
    }
}
