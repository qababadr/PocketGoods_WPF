using Core.DI.Container;
using Microsoft.Extensions.DependencyInjection;
using WishlistFeature.Data.Repository;
using WishlistFeature.Domain.Repository;
using WishlistFeature.Domain.UseCase;
using WishlistFeature.Presentation.Screen;

namespace WishlistFeature.Data.DI;

public sealed class WishlistFeatureDomainModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsSingleton<IWishlistRepository, WishlistRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideWishlistUseCases);


        AppContainer
            .Shared
            .RegisterAsSingleton<WishlistManagerViewModel>();
    }

    private static WishlistUseCases ProvideWishlistUseCases(IServiceProvider provider)
    {
        IWishlistRepository repository = provider.GetRequiredService<IWishlistRepository>();
        return new WishlistUseCases(
            new GetEntireWishlistUseCase(repository),
            new ToggleWishlistUseCase(repository)
        );
    }
}
