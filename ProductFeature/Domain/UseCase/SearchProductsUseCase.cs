using Core.Domain.Model;
using Core.Domain.Model.Pagination;
using Core.Util.Api;
using ProductFeature.Domain.Repository;

namespace ProductFeature.Domain.UseCase;

public sealed class SearchProductsUseCase(IProductRepository repository)
{
    public IObservable<Resource<PaginationResponse<ProductPreview>>> Invoke(
        string query,
        int page
    ) => repository.SearchProducts(query, page);
}