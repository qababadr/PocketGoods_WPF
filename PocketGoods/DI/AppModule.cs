using Core.DI.Container;
using CoreUI.Component.Snackbar;
using PocketGoods.Main;
using PocketGoods.SplashScreen;

namespace PocketGoods.DI;

public sealed class AppModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsSingleton<SnackbarController>();

        AppContainer
            .Shared
            .RegisterAsSingleton<SplashScreenWindow>();

        AppContainer
            .Shared
            .RegisterAsSingleton<MainViewModel>();

        AppContainer
            .Shared
            .RegisterAsSingleton<MainWindow>();


    }
}
