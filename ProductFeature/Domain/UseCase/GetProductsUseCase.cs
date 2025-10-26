using Core.Domain.Model;
using Core.Domain.Model.Pagination;
using Core.Util.Api;
using ProductFeature.Domain.Repository;

namespace ProductFeature.Domain.UseCase;

public sealed class GetProductsUseCase(IProductRepository repository)
{
    public IObservable<Resource<PaginationResponse<ProductPreview>>> Invoke(int page)
        => repository.GetProducts(page);
}
