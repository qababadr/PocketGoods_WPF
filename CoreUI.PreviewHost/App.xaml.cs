using Core.DI.Container;
using CoreUI.PreviewHost.DI;
using System.Windows;

namespace CoreUI.PreviewHost;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public App()
    {
        AppContainer
            .Shared
            .RegisterModule(new CoreUIPreviewModule())
            .Build();
    }
}
