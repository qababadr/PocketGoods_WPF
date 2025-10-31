using AuthenticationFeature.Presentation.Component.Auth;
using Core.DI.Container;
using CoreUI.Component.Snackbar;
using CoreUI.Local;
using CoreUI.Util;
using PocketGoods.Util;
using ProductFeature.Presentation.Screen;
using System.Windows.Controls;
using System.Windows.Data;

namespace PocketGoods.Main;

/// <summary>
/// Interaction logic for HomeScreen.xaml
/// </summary>
public partial class HomeScreen : Page
{

    public event EventHandler<long>? LearnMoreClick;

    private readonly AuthViewModel? _authViewModel;
    private readonly ProductViewModel? _productViewModel;
    private readonly MainViewModel? _mainViewModel;
    private readonly SnackbarController? _snackbarController;


    public HomeScreen()
    {
        _authViewModel = AppContainer
            .Shared
            .Resolve<AuthViewModel>();

        _productViewModel = AppContainer
            .Shared
            .Resolve<ProductViewModel>();

        _mainViewModel = AppContainer
            .Shared
            .Resolve<MainViewModel>();

        _snackbarController = AppContainer
            .Shared
            .Resolve<SnackbarController>();


        InitializeComponent();
        InitializeHomeScreenDependencies();

        Loaded += (_, e) =>
        {
            _productViewModel?.OnEvent(new GetProducts(1));
        };
    }

    private void InitializeHomeScreenDependencies()
    {
        if (_authViewModel == null
            || _productViewModel == null
            || _mainViewModel == null)
            return;

        _mainViewModel.OnUnAuthenticated += () =>
        {
            _snackbarController?.TryShowSnackbar(
                SnackbarSeverity.Error,
                StringResource.TxtUnauthenticated
            );
        };

        BindingMaker.Bind(
            target: ProductsFragmentSection,
            targetProp: ProductsFragment.AuthenticatedUserProperty,
            source: _authViewModel,
            sourcePropName: nameof(_authViewModel.AuthenticatedUser),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: ProductsFragmentSection,
            targetProp: ProductsFragment.PaginationTriggerCommandProperty,
            source: _productViewModel,
            sourcePropName: nameof(_productViewModel.GetProductsCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: ProductsFragmentSection,
            targetProp: ProductsFragment.StateProperty,
            source: _productViewModel,
            sourcePropName: nameof(_productViewModel.State),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: ProductsFragmentSection,
            targetProp: ProductsFragment.ToggleWishlistCommandProperty,
            source: _mainViewModel,
            sourcePropName: nameof(_mainViewModel.ToggleWishlistCommand),
            mode: BindingMode.OneWay
        );
    }

    private void OnLearnMoreClick(object sender, long productId)
    {
        LearnMoreClick?.Invoke(this, productId);
    }
}
