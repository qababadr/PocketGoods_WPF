using Core.Data.Local.Database;
using Core.DI.Container;
using Core.Util.Api;
using Core.Util.Crypto;
using Core.Util.Dispatcher;
using Core.Util.Miscellaneous;

namespace Core.DI;

public sealed class CoreDataModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsSingleton(provider
                => new ApiServiceBuilder()
                .BaseUrl(Constant.API_BASE_URL)
                .WithLogger()
                .Build()
            );

        AppContainer
            .Shared
            .RegisterAsSingleton<PocketGoodsDatabaseContext>();

        AppContainer
            .Shared
            .RegisterAsSingleton<ICryptoService, CryptoServiceImpl>();

        AppContainer
            .Shared
            .RegisterAsSingleton<IDispatcher, DispatcherImpl>();
    }
}
