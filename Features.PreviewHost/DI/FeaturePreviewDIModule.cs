using Core.DI.Container;
using CoreUI.Component.Snackbar;

namespace Features.PreviewHost.DI;

sealed class FeaturePreviewDIModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsSingleton<SnackbarController>();
    }
}
