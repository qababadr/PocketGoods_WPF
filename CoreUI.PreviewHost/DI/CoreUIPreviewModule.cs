using Core.DI.Container;
using CoreUI.Component.Snackbar;

namespace CoreUI.PreviewHost.DI;

sealed class CoreUIPreviewModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsSingleton<SnackbarController>();
    }
}
