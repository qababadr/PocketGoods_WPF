using AuthenticationFeature.Presentation.Component.Auth;
using Core.DI.Container;
using Core.Domain.Model;
using CoreUI.Component;
using CoreUI.Component.Dialog;
using CoreUI.Component.Snackbar;
using CoreUI.Local;
using CoreUI.Util;
using PocketGoods.Main;
using PocketGoods.OnBoarding;
using PocketGoods.Routes;
using PocketGoods.Util;
using ProductFeature.Presentation.Screen;
using System.Windows;
using System.Windows.Data;
using System.Windows.Navigation;
using WishlistFeature.Presentation.Component;
using WishlistFeature.Presentation.Screen;

namespace PocketGoods;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly AuthViewModel? _authViewModel =
        AppContainer.Shared.Resolve<AuthViewModel>();

    private readonly ProductViewModel? _productViewModel =
        AppContainer.Shared.Resolve<ProductViewModel>();

    private readonly MainViewModel? _mainViewModel =
        AppContainer.Shared.Resolve<MainViewModel>();

    private readonly SnackbarController? _snackbarController =
        AppContainer.Shared.Resolve<SnackbarController>();

    private readonly WishlistManagerViewModel? _wishlistManagerViewModel =
        AppContainer.Shared.Resolve<WishlistManagerViewModel>();

    public MainWindow()
    {
        InitializeComponent();
        InitializeMainViewModelActions();
        InitializeAuthViewModelActions();
        InitializeSnackbar();

        MainLayout.LayoutMounted += OnLayoutMounted;
    }

    public void NavigateToHomeScreen(NavigationService navigationService)
    {
        HomeScreen screen = new();

        screen.LearnMoreClick += OnLearnMoreClick;

        _mainViewModel?.OnEvent(
            new OnSetCurrentDestination(new HomeScreenDestination()
        ));

        navigationService.Navigate(screen);
    }

    public void NavigateToProductDetailScreen(long productId)
    {
        if (MainLayout.NavigationService == null
            || _productViewModel == null
            || _snackbarController == null
            || _authViewModel == null
            || _mainViewModel == null
        ) return;

        ProductDetailScreen screen = new(productId)
        {
            DataContext = _productViewModel,
            ToggleWishlistCommandParameter = productId
        };

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductDetailScreen.StateProperty,
            source: _productViewModel,
            sourcePropName: nameof(_productViewModel.State),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductDetailScreen.ToggleWishlistCommandProperty,
            source: _mainViewModel,
            sourcePropName: nameof(_mainViewModel.ToggleWishlistCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductDetailScreen.AuthenticatedUserProperty,
            source: _authViewModel,
            sourcePropName: nameof(_authViewModel.AuthenticatedUser),
            mode: BindingMode.OneWay
        );

        screen.Mounted += (_, productId) =>
        {
            _productViewModel.OnEvent(
               new ProductFeature.Presentation.Screen.ResetBreadcrumbNavigation()
           );

            _productViewModel.OnEvent(
                new LoadProduct(
                    ProductId: productId,
                    OnError: (exp) =>
                    {
                        if (exp != null)
                        {
                            NavigateToPage404();

                            _snackbarController?.TryShowSnackbar(
                                SnackbarSeverity.Error,
                                StringResource.ErrFetchingData
                            );
                        }
                    }
                )
            );
        };

        screen.BreadcrumbItemClickTriggered += (sender, navigationData) =>
        {
            if (navigationData.NavigationService == null)
                return;

            if (navigationData.Data.Equals("Home"))
                NavigateToHomeScreen(navigationData.NavigationService);
        };

        _mainViewModel?.OnEvent(
            new OnSetCurrentDestination(
                new ProductDetailScreenDestination(productId)
            )
        );

        MainLayout
            .NavigationService
            .Navigate(screen);
    }

    public void NavigateToWishlistManagerScreen(bool isUnAuthenticated)
    {
        if (_wishlistManagerViewModel == null
            || MainLayout.NavigationService == null)
            return;

        if (isUnAuthenticated)
            NavigateToPage401(MainLayout.NavigationService);

        else
        {
            _wishlistManagerViewModel.OnWishlistItemDeleteSuccess += (_) =>
            {
                DialogController.TryClose(UIConstants.AppDialogHost);

                _snackbarController?.TryShowSnackbar(
                    SnackbarSeverity.Success,
                    StringResource.TxtRemovedFromWishlist
                );
            };

            _wishlistManagerViewModel.OnWishlistItemDeleteError += (_) =>
            {
                _snackbarController?.TryShowSnackbar(
                    SnackbarSeverity.Error,
                    StringResource.ErrRemoveFromWishlist
                );
            };

            WishlistManagerScreen screen = new()
            {
                DataContext = _wishlistManagerViewModel
            };

            screen.Loaded += (_, _) =>
            {
                _wishlistManagerViewModel.OnEvent(
                    new GetWishlistItems(
                        () =>
                        {
                            _snackbarController?.TryShowSnackbar(
                                SnackbarSeverity.Error,
                                StringResource.ErrFetchingData
                            );
                        }
                    )
                );
            };

            BindingMaker.Bind(
                target: screen,
                targetProp: WishlistManagerScreen.StateProperty,
                source: _wishlistManagerViewModel,
                sourcePropName: nameof(_wishlistManagerViewModel.State),
                mode: BindingMode.OneWay
            );

            screen.DeleteClick += OnDeleteClick;
            screen.ProductClick += OnProductClick;
            screen.BreadcrumbItemClickTriggered += OnBreadcrumbItemClickTriggered;

            _mainViewModel?.OnEvent(
                new OnSetCurrentDestination(
                    new WishlistManagerScreenDestination()
                )
            );

            _wishlistManagerViewModel.OnEvent(
                new WishlistFeature.Presentation.Screen.ResetBreadcrumbNavigation()
            );

            MainLayout
                .NavigationService
                .Navigate(screen);
        }
    }

    private void OnLayoutMounted(object? sender, EventArgs e)
    {
        if (MainLayout.NavigationService == null)
            return;

        MainLayout
            .NavigationService
            .Navigate(new HomeScreen());
    }

    private void OnSearchClick(object sender, NavigationData<string> navigationData)
    {
        if (navigationData.NavigationService == null
            || _productViewModel == null
            || _authViewModel == null
            || _mainViewModel == null)
            return;

        ProductSearchResultScreen screen = new()
        {
            DataContext = _productViewModel,
        };

        screen.Loaded += (_, _) =>
        {
            _productViewModel.OnEvent(
                new SetCurrentBreadcrumbNavigation(StringResource.LblSearch)
            );
            _productViewModel.OnEvent(new SearchProducts(1));
        };

        screen.BreadcrumbItemClickTriggered += (_, breadcrumb) =>
        {
            if (breadcrumb.Equals("Home"))
                NavigateToHomeScreen(navigationData.NavigationService);
        };

        screen.LearnMoreClick += OnLearnMoreClick;

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductSearchResultScreen.StateProperty,
            source: _productViewModel,
            sourcePropName: nameof(_productViewModel.State),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductSearchResultScreen.PaginationTriggerCommandProperty,
            source: _productViewModel,
            sourcePropName: nameof(_productViewModel.SearchProductsCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductSearchResultScreen.AuthenticatedUserProperty,
            source: _authViewModel,
            sourcePropName: nameof(_authViewModel.AuthenticatedUser),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: screen,
            targetProp: ProductSearchResultScreen.ToggleWishlistCommandProperty,
            source: _mainViewModel,
            sourcePropName: nameof(_mainViewModel.ToggleWishlistCommand),
            mode: BindingMode.OneWay
        );

        _mainViewModel?.OnEvent(
            new OnSetCurrentDestination(new ProductSearchResultScreenDestination())
        );

        navigationData
            .NavigationService
            .Navigate(screen);
    }

    private void OnLearnMoreClick(object? sender, long productId)
    {
        NavigateToProductDetailScreen(productId);
    }

    private void NavigateToPage404()
    {
        if (MainLayout.NavigationService == null)
            return;

        Page404 screen = new();
        screen.OnReturnHomeClick += (s, args) =>
        {
            _mainViewModel?.OnEvent(new OnSetCurrentDestination(new HomeScreenDestination()));
            MainLayout.NavigationService?.Navigate(new HomeScreen());
        };
        MainLayout.NavigationService.Navigate(screen);
    }

    private void OnSearchClear(object sender, EventArgs e)
    {
        if (_productViewModel == null)
            return;
        _productViewModel.OnEvent(new ClearSearch());
    }

    private void OnLogoClick(object sender, EventArgs e)
    {
        if (MainLayout.NavigationService == null)
            return;

        NavigateToHomeScreen(MainLayout.NavigationService);
    }

    private void OnSuggestedProductSelected(
        object sender,
        NavigationData<ProductPreview> navigationData
    )
    {
        ProductPreview product = navigationData.Data;
        NavigateToProductDetailScreen(productId: product.Id);
    }

    private void OnWishlistManagerClick(object sender, EventArgs e)
    {
        NavigateToWishlistManagerScreen(
            isUnAuthenticated: _authViewModel?.AuthenticatedUser == null
        );
    }

    private void OnBreadcrumbItemClickTriggered(object? sender, string breadcumb)
    {
        if (MainLayout.NavigationService == null)
            return;

        if (breadcumb.Equals("Home"))
            NavigateToHomeScreen(MainLayout.NavigationService);
    }

    private void OnProductClick(object? sender, NavigationData<long> navigationData)
    {
        long productId = navigationData.Data;
        NavigateToProductDetailScreen(productId);
    }

    private async void OnDeleteClick(object? sender, WishlistItem wishlistItem)
    {
        if (_wishlistManagerViewModel == null || _mainViewModel?.UserId == null)
            return;

        _wishlistManagerViewModel.OnEvent(
            new SetSelectedWishlistItem(wishlistItem)
        );

        DeleteWishlistItemDialogContent confirmDialog = new()
        {
            DataContext = _wishlistManagerViewModel,
            ProductTitle = wishlistItem.ProductDetail?.Title ?? string.Empty,
            DeleteCommandParameter = _mainViewModel.UserId
        };

        BindingMaker.Bind(
            target: confirmDialog,
            targetProp: DeleteWishlistItemDialogContent.DeleteCommandProperty,
            source: _wishlistManagerViewModel,
            sourcePropName: nameof(_wishlistManagerViewModel.DeleteWishlistItemCommand),
            mode: BindingMode.OneWay
        );

        confirmDialog.CloseDialogClick += (_, _) =>
        {
            DialogController.TryClose(UIConstants.AppDialogHost);
        };

        await DialogController
            .ShowDialog(confirmDialog, UIConstants.AppDialogHost);
    }

    private void InitializeSnackbar()
    {
        AppSnackbar.DataContext = _snackbarController;
    }

    private void InitializeAuthViewModelActions()
    {
        if (_authViewModel == null)
            return;

        _authViewModel.OnUnAuthenticated += OnUnAuthenticated;
    }

    private void OnUnAuthenticated()
    {
        if (_mainViewModel == null
            || _authViewModel == null
            || MainLayout.NavigationService == null
        ) return;

        if (!_mainViewModel.State.LatestVisitedScreen.IsPublic)
            NavigateToPage401(MainLayout.NavigationService);
    }

    private void NavigateToPage401(NavigationService navigationService)
    {
        Page401 screen = new();

        screen.OnReturnHomeClick += (s, args) =>
        {
            _mainViewModel?.OnEvent(
                new OnSetCurrentDestination(new HomeScreenDestination())
            );

            navigationService.Navigate(new HomeScreen());
        };

        navigationService.Navigate(screen);
    }

    private void InitializeMainViewModelActions()
    {
        if (_mainViewModel == null)
            return;

        _mainViewModel.OnProductAddedToWishlist += OnProductAddedToWishlist;
        _mainViewModel.OnProductRemovedFromWishlist += OnProductRemovedFromWishlist;
    }

    private void OnProductRemovedFromWishlist()
    {
        _snackbarController?.TryShowSnackbar(
            SnackbarSeverity.Success,
            StringResource.TxtRemovedFromWishlist
        );
    }

    private void OnProductAddedToWishlist()
    {
        _snackbarController?.TryShowSnackbar(
            SnackbarSeverity.Success,
            StringResource.TxtAddedToWishlist
        );
    }
}