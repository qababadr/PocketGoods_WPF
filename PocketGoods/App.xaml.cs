using AuthenticationFeature.Domain.UseCase;
using AuthenticationFeature.Presentation.Component.Auth;
using Core.Data.Local.Database;
using Core.DI.Container;
using Core.Util.Crypto;
using Core.Util.Miscellaneous;
using CoreUI.Component.Snackbar;
using CoreUI.Local;
using CoreUI.Theme;
using PocketGoods.DI;
using PocketGoods.Main;
using PocketGoods.OnBoarding;
using PocketGoods.Routes;
using PocketGoods.SplashScreen;
using PocketGoods.Util;
using System.Windows;
using System.Windows.Media;

namespace PocketGoods;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private SplashScreenWindow? _splashScreen;
    private MainViewModel? _mainViewModel;
    private SnackbarController? _snackbarController;
    private MainWindow? _mainWindow;
    private PocketGoodsDatabaseContext? _databaseContext;
    private AuthViewModel? _authViewModel;

    public App()
    {
        Exit += OnExit;
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        InstallDependencies(e);

        _splashScreen = AppContainer.Shared.Resolve<SplashScreenWindow>();
        _mainViewModel = AppContainer.Shared.Resolve<MainViewModel>();
        _snackbarController = AppContainer.Shared.Resolve<SnackbarController>();
        _mainWindow = AppContainer.Shared.Resolve<MainWindow>();
        _databaseContext = AppContainer.Shared.Resolve<PocketGoodsDatabaseContext>();
        _authViewModel = AppContainer.Shared.Resolve<AuthViewModel>();

        RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.Default;

        RunStartupFlowAsync();
    }

    private async void RunStartupFlowAsync()
    {
        Destination? latestDestination = null;

        MainWindow = _splashScreen;
        _splashScreen?.Show();

        await Task.Delay(1000);

        try
        {
            _databaseContext?.Database.EnsureCreated();
        }
        catch { }

        if (_splashScreen != null && _mainViewModel != null)
        {
            _mainViewModel.OnEvent(
                new OnLoadData(
                    OnLoadApplicationSettingStarted: () =>
                    {
                        _splashScreen.TextLoader = StringResource.LoadingAppSettingsTxt;
                    },
                    OnCheckingCredentialsStarted: () =>
                    {
                        _splashScreen.TextLoader = StringResource.AuthCheckTxt;
                    },
                    OnAuthSuccess: async (user) =>
                    {
                        _authViewModel?.OnEvent(new SetAuthenticatedUser(user));

                        string? username = user?.Name;

                        try
                        {
                            _splashScreen.TextLoader = StringResource.LoadingStoreTxt;

                            await Task.Delay(1000);

                            _splashScreen.Close();
                            MainWindow = _mainWindow;
                            _mainWindow?.Show();

                            HandleNavigationRecovery(
                                latestDestination,
                                username == null
                            );

                            if (_snackbarController != null && username != null)
                            {
                                _snackbarController?.TryShowSnackbar(
                                    SnackbarSeverity.Success,
                                    string.Format(
                                        StringResource.TxtLoggedIn,
                                        username
                                    )
                                );
                            }
                        }
                        catch { }
                    },
                    OnAuthFailed: async (exp) =>
                    {
                        try
                        {
                            _splashScreen.TextLoader = StringResource.LoadingStoreTxt;
                            await Task.Delay(1000);

                            _splashScreen.Close();
                            MainWindow = _mainWindow;
                            _mainWindow?.Show();

                            HandleNavigationRecovery(latestDestination, true);
                        }
                        catch { }
                    },
                    OnThemeLoaded: (isDarkMode) =>
                    {
                        switch (isDarkMode)
                        {
                            case true:
                                ThemeSwitcher.ApplyDarkTheme();
                                break;

                            case false:
                                ThemeSwitcher.ApplyLightTheme();
                                break;
                        }
                    },
                    OnLatestDetinationLoaded: (destination) =>
                    {
                        latestDestination = destination;
                    }
                )
            );
        }
    }

    private void HandleNavigationRecovery(
        Destination? latestDestination,
        bool isUnAuthenticated
    )
    {
        if (_mainWindow == null || latestDestination == null)
            return;

        switch (latestDestination)
        {
            case HomeScreenDestination:
                if (_mainWindow.MainLayout.NavigationService == null)
                    return;

                _mainWindow
                    .NavigateToHomeScreen(_mainWindow.MainLayout.NavigationService);
                break;

            case ProductDetailScreenDestination:
                long? productId = latestDestination
                    .TryGetPathValue()?.ToLong();

                if (productId == null)
                    return;

                _mainWindow.NavigateToProductDetailScreen(productId.Value);

                break;

            case WishlistManagerScreenDestination:
                _mainWindow.NavigateToWishlistManagerScreen(isUnAuthenticated);
                break;
        }
    }

    private static void InstallDependencies(StartupEventArgs e)
    {
        if (IsRunningInTestMode(e))
            AppDependencies.InstallTestDependencies();
        else
            AppDependencies.InstallDependencies();
    }

    private static bool IsRunningInTestMode(StartupEventArgs e)
    {
        var envArg = e.Args.FirstOrDefault(
            a => a.StartsWith("--env=", StringComparison.OrdinalIgnoreCase));

        if (envArg != null)
        {
            var envValue = envArg.Split('=')[1];
            return string.Equals(
                envValue,
                Constant.POCKETGOODS_ENV_TEST_MODE,
                StringComparison.OrdinalIgnoreCase
            );
        }
        return false;
    }

    private async void OnExit(object sender, ExitEventArgs e)
    {
        try
        {
            ICryptoService? cryptoService = AppContainer
                .Shared
                .Resolve<ICryptoService>();

            AuthenticationUseCases? useCases = AppContainer
                .Shared
                .Resolve<AuthenticationUseCases>();

            if (cryptoService == null || useCases == null)
                return;

            await useCases.ClearCachedUser.Invoke();

            if (cryptoService.ProtectedFileExist(Constant.TOKEN_FILENAME))
                cryptoService.DeleteProtectedFile(Constant.TOKEN_FILENAME);
        }
        catch { }
    }
}
