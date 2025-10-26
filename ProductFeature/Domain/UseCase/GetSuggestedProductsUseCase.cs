using Core.Domain.Model;
using Core.Util.Api;
using ProductFeature.Domain.Repository;

namespace ProductFeature.Domain.UseCase;

public sealed class GetSuggestedProductsUseCase(IProductRepository repository)
{
    public IObservable<Resource<List<ProductPreview>>> Invoke(string query)
        => repository.GetSuggestedProducts(query);
}