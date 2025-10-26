namespace ProductFeature.Domain.UseCase;

public sealed class ProductUseCases(
    GetProductsUseCase GetProducts,
    GetProductUseCase GetProduct,
    GetSuggestedProductsUseCase GetSuggestedProducts,
    SearchProductsUseCase SearchProducts
)
{
    public GetProductsUseCase GetProducts { get; } = GetProducts;
    public GetProductUseCase GetProduct { get; } = GetProduct;
    public GetSuggestedProductsUseCase GetSuggestedProducts { get; } = GetSuggestedProducts;
    public SearchProductsUseCase SearchProducts { get; } = SearchProducts;
}
