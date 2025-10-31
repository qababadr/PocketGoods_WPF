using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using ProductFeature.Data.Repository;
using ProductFeature.Domain.Repository;
using ProductFeature.Domain.UseCase;
using ProductFeature.Presentation.Screen;
using Xunit.Abstractions;

namespace Features.Tests.ProductFeatureTests.Presentation.Screen;

public class ProductViewModelTest : IntegrationTest
{
    private readonly ProductUseCases useCases;
    private readonly ProductViewModel viewModel;

    public ProductViewModelTest(ITestOutputHelper output) : base(output)
    {
        IProductRepository repository = new ProductRepositoryImpl(
                    apiService: apiService,
                    database: context
                );

        useCases = new ProductUseCases(
            GetProducts: new GetProductsUseCase(repository),
            GetProduct: new GetProductUseCase(repository),
            GetSuggestedProducts: new GetSuggestedProductsUseCase(repository),
            SearchProducts: new SearchProductsUseCase(repository)
        );

        viewModel = new ProductViewModel(useCases);
    }

    [Fact]
    public async Task Test_getProducts_should_return_success_with_list_of_product_previews()
    {
        int page = 1;
        var tcs = new TaskCompletionSource<ProductState>();
        List<ProductPreview> correctData =
        [
            .. MockData
                .ProductsPaginationResponse
                .Data
                .Select((dto) => dto.ToProductPreview())
        ];


        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.State))
            {
                var state = viewModel.State;

                if (state.Products.Count > 0)
                    tcs.TrySetResult(state);
            }
        };

        viewModel.OnEvent(new GetProducts(page));

        var result = await Task.WhenAny(
            tcs.Task,
            Task.Delay(TimeSpan.FromSeconds(5))
        );

        if (result != tcs.Task)
            throw new TimeoutException("Test timed out waiting for state update");

        ProductState? finalState = await tcs.Task;

        finalState.Products.Should().NotBeNull();
        finalState.Products.Should().NotBeEmpty("Expecting at least one product");
        finalState.Products.Should().BeEquivalentTo(correctData);
    }

    [Fact]
    public async Task Test_loadProduct_should_return_the_correct_product_detail()
    {
        Product correctProduct = MockData
            .SunGlassesProductResponse
            .Data
            .ToProduct();

        var tcs = new TaskCompletionSource<ProductState>();

        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.State))
            {
                var state = viewModel.State;

                if (!state.IsPageLoading)
                {
                    if (state.Product != null)
                        tcs.TrySetResult(state);
                }
            }
        };

        viewModel.OnEvent(new LoadProduct(
            correctProduct.Id,
            OnError: (exp) =>
            {
                exp
                .Should()
                .BeNull("Expected no error when loading product");
            }
        ));

        var result = await Task.WhenAny(
            tcs.Task,
            Task.Delay(TimeSpan.FromSeconds(5))
        );

        if (result != tcs.Task)
            throw new TimeoutException("Test timed out waiting for state update");

        ProductState finalState = await tcs.Task;

        finalState.Product.Should().NotBeNull();
        finalState.Product.Should().BeEquivalentTo(correctProduct);
    }

    [Fact]
    public async Task Test_loadProduct_should_return_no_product_detail_after_passing_non_existing_product()
    {
        long nonExistingProductId = -9999999;
        var tcs = new TaskCompletionSource<ProductState>();

        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.State))
            {
                var state = viewModel.State;

                if (!state.IsPageLoading)
                {
                    if (state.Product == null)
                        tcs.TrySetResult(state);
                }
            }
        };

        viewModel.OnEvent(new LoadProduct(
            nonExistingProductId,
            OnError: (exp) =>
            {
                exp
                .Should()
                .NotBeNull("Expected an error when loading non-existing product");
            }
        ));

        var result = await Task.WhenAny(
            tcs.Task,
            Task.Delay(TimeSpan.FromSeconds(5))
        );

        if (result != tcs.Task)
            throw new TimeoutException("Test timed out waiting for state update");

        ProductState? finalState = await tcs.Task;

        finalState.Product.Should().BeNull();
    }

    [Fact]
    public async Task Test_searchSuggestions_should_give_suggested_products()
    {
        string query = "s";
        var correctSuggestions = MockData
            .SuggestedProducts(query)
            .Data.Select((dto) => dto.ToProductPreview());

        var tcs = new TaskCompletionSource<ProductState>();

        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.State))
            {
                var state = viewModel.State;

                if (!state.IsSearching)
                {
                    if (state.SuggestedProducts.Count > 0)
                        tcs.TrySetResult(state);
                }
            }
        };

        viewModel.SearchQuery = query;

        var result = await Task.WhenAny
            (tcs.Task,
            Task.Delay(TimeSpan.FromSeconds(5))
        );

        if (result != tcs.Task)
            throw new TimeoutException("Test timed out waiting for state update");

        ProductState? finalState = await tcs.Task;

        finalState.SuggestedProducts.Should().NotBeNull();
        finalState.SuggestedProducts.Should().NotBeEmpty("Expected at least one product");
        finalState.SuggestedProducts.Should().BeEquivalentTo(correctSuggestions);
    }

    [Fact]
    public async Task Test_searchProducts_should_give_non_empty_products_matching_the_search_query()
    {
        string query = "s";
        var correctProducts = MockData
            .SearchPaginationResponse(query)
            .Data.Select((dto) => dto.ToProductPreview());

        var tcs = new TaskCompletionSource<ProductState>();

        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.State))
            {
                var state = viewModel.State;

                if (!state.IsPageLoading)
                {
                    if (state.SearchResult.Count > 0)
                        tcs.TrySetResult(state);
                }
            }
        };

        viewModel.SearchQuery = query;
        viewModel.OnEvent(new SearchProducts(1));

        var result = await Task.WhenAny(
            tcs.Task,
            Task.Delay(TimeSpan.FromSeconds(5))
        );

        if (result != tcs.Task)
            throw new TimeoutException("Test timed out waiting for state update");

        ProductState? finalState = await tcs.Task;

        finalState.SearchResult.Should().NotBeNull();
        finalState.SearchResult.Should().NotBeEmpty("Expected at least one product");
        finalState.SearchResult.Should().BeEquivalentTo(correctProducts);
    }

    [Fact]
    public async Task Test_searchProducts_should_give_empty_products_list_when_passing_non_existing_product_title()
    {
        string query = "some random product title that does not exist";
        var results = new List<Resource<List<ProductPreview>>>();

        var tcs = new TaskCompletionSource<ProductState>();

        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.State))
            {
                var state = viewModel.State;

                if (!state.IsPageLoading)
                {
                    if (state.SearchResult.Count == 0)
                        tcs.TrySetResult(state);
                }
            }
        };

        viewModel.SearchQuery = query;
        viewModel.OnEvent(new SearchProducts(1));

        var result = await Task.WhenAny(
            tcs.Task,
            Task.Delay(TimeSpan.FromSeconds(5))
        );

        if (result != tcs.Task)
            throw new TimeoutException("Test timed out waiting for state update");

        ProductState? finalState = await tcs.Task;

        finalState.SearchResult.Should().NotBeNull();
        finalState.SearchResult.Should().BeEmpty();
    }
}
