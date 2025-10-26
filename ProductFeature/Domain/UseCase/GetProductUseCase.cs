using Core.Domain.Model;
using Core.Util.Api;
using ProductFeature.Domain.Repository;

namespace ProductFeature.Domain.UseCase;

public sealed class GetProductUseCase(IProductRepository repository)
{
    public IObservable<Resource<Product?>> Invoke(long id)
        => repository.GetProduct(id);

}