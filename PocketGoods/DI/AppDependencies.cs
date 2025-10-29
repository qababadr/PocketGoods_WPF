using AuthenticationFeature.Data.DI;
using Core.DI;
using Core.DI.Container;
using ProductFeature.Data.DI;
using SettingsFeature.Data.DI;
using WishlistFeature.Data.DI;

namespace PocketGoods.DI;

public sealed class AppDependencies
{
    public static void InstallDependencies()
    {
        AppContainer
            .Shared
            .RegisterModule(new CoreDataModule())
            .RegisterModule(new AuthenticationFeatureDomainModule())
            .RegisterModule(new ProductFeatureDomainModule())
            .RegisterModule(new WishlistFeatureDomainModule())
            .RegisterModule(new ApplicationSettingsFeatureDomainModule())
            .RegisterModule(new AppModule())
            .Build();
    }

    public static void InstallTestDependencies()
    {
        AppContainer
            .Shared
            .RegisterModule(new AppTestModule())
            .Build();
    }
}
