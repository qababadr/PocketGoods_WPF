using Core.Domain.Model;
using Core.Domain.Model.Pagination;
using Core.Util.Api;

namespace ProductFeature.Domain.Repository;

public interface IProductRepository
{
    public IObservable<Resource<PaginationResponse<ProductPreview>>> GetProducts(int page);

    public IObservable<Resource<Product?>> GetProduct(long id);

    public IObservable<Resource<List<ProductPreview>>> GetSuggestedProducts(string query);

    public IObservable<Resource<PaginationResponse<ProductPreview>>> SearchProducts(
        string query,
        int page
    );
}
