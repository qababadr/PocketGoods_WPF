using Core.DI.Container;
using Features.PreviewHost.DI;
using System.Windows;

namespace Features.PreviewHost;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public App()
    {
        AppContainer
            .Shared
            .RegisterModule(new FeaturePreviewDIModule())
            .Build();
    }
}
