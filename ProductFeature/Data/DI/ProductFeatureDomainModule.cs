using Core.DI.Container;
using Microsoft.Extensions.DependencyInjection;
using ProductFeature.Data.Repository;
using ProductFeature.Domain.Repository;
using ProductFeature.Domain.UseCase;
using ProductFeature.Presentation.Screen;

namespace ProductFeature.Data.DI;

public sealed class ProductFeatureDomainModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsSingleton<IProductRepository, ProductRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideProductUseCases);

        AppContainer
            .Shared
            .RegisterAsSingleton<ProductViewModel>();
    }

    private static ProductUseCases ProvideProductUseCases(IServiceProvider provider)
    {
        IProductRepository productRepository = provider
            .GetRequiredService<IProductRepository>();

        return new ProductUseCases(
            GetProducts: new GetProductsUseCase(repository: productRepository),
            GetProduct: new GetProductUseCase(repository: productRepository),
            GetSuggestedProducts: new GetSuggestedProductsUseCase(repository: productRepository),
            SearchProducts: new SearchProductsUseCase(repository: productRepository)
        );
    }
}
