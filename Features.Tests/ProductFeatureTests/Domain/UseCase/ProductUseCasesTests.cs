using Core.Data.Local.Entity;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Domain.Model.Pagination;
using Core.Util.Api;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductFeature.Data.Repository;
using ProductFeature.Domain.Repository;
using ProductFeature.Domain.UseCase;
using System.Reactive.Linq;
using Xunit.Abstractions;

namespace Features.Tests.ProductFeatureTests.Domain.UseCase;

public class ProductUseCasesTests : IntegrationTest
{
    private readonly ProductUseCases useCases;
    public ProductUseCasesTests(ITestOutputHelper output) : base(output)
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
    }

    [Fact]
    public async Task Test_getProducts_useCase_should_return_success_with_list_of_product_previews()
    {
        int currentPage = 1;
        var results = new List<Resource<PaginationResponse<ProductPreview>>>();
        List<ProductPreview> correctData =
        [
            .. MockData.ProductsPaginationResponse.Data.Select(
                (dto) => dto.ToProductPreview()
            ),
        ];

        await useCases
            .GetProducts
            .Invoke(currentPage)
            .Do(resource =>
            {
                if (resource != null)
                    results.Add(resource);
            })
            .LastOrDefaultAsync();

        var loading = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Loading>()
            .FirstOrDefault();

        loading.Should().NotBeNull();
        loading.Data?.Data.Should().BeEmpty();

        var success = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Success>()
            .FirstOrDefault();

        success.Should().NotBeNull();
        success.Data?.Data.Should().NotBeEmpty();
        success.Data?.Data.Should().BeEquivalentTo(correctData);

        var error = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Error>()
            .FirstOrDefault();

        error.Should().BeNull();
    }

    [Fact]
    public async Task Test_getProduct_useCase_should_return_the_correct_cached_product_detail()
    {
        Product correctProduct = MockData
            .SunGlassesProductResponse
            .Data
            .ToProduct();

        var results = new List<Resource<Product?>>();

        await MockData.SeedUserData(context);

        await useCases
            .GetProduct.Invoke(id: correctProduct.Id)
            .Do(resource =>
            {
                if (resource != null)
                    results.Add(resource);
            })
            .LastOrDefaultAsync();

        var loading = results
            .OfType<Resource<Product?>.Loading>()
            .FirstOrDefault();

        loading.Should().NotBeNull();
        loading.Data?.Should().NotBeNull();

        var success = results
            .OfType<Resource<Product?>
            .Success>()
            .FirstOrDefault();

        success.Should().NotBeNull();
        success.Data?.Should().NotBeNull();
        success.Data?.Should().BeEquivalentTo(correctProduct);

        ProductEntity? cachedProduct = await context
            .ProductEntities
            .Include(p => p.Media)
            .FirstOrDefaultAsync(p => p.Id == correctProduct.Id);

        cachedProduct.Should().NotBeNull();
        cachedProduct.ToProduct().Should().BeEquivalentTo(correctProduct);

        var error = results
            .OfType<Resource<Product?>
            .Error>()
            .FirstOrDefault();

        error.Should().BeNull();
    }

    [Fact]
    public async Task Test_getProduct_useCase_should_return_error_when_passing_non_existing_product()
    {
        long productId = -99999999;
        var results = new List<Resource<Product?>>();

        await useCases
            .GetProduct.Invoke(id: productId)
            .Do(resource =>
            {
                if (resource != null)
                {
                    results.Add(resource);
                }
            })
            .LastOrDefaultAsync();

        var loading = results
            .OfType<Resource<Product?>
            .Loading>()
            .FirstOrDefault();

        loading.Should().NotBeNull();
        loading.Data?.Should().BeNull();

        var error = results
            .OfType<Resource<Product?>
            .Error>()
            .FirstOrDefault();

        error.Should().NotBeNull();
        error.Data?.Should().BeNull();

        var success = results
            .OfType<Resource<Product?>
            .Success>()
            .FirstOrDefault();

        success.Should().BeNull();
    }

    [Fact]
    public async Task Test_getSuggestedProducts_useCase_should_give_suggested_products()
    {
        string query = "s";
        var results = new List<Resource<List<ProductPreview>>>();
        var correctSuggestions = MockData
            .SuggestedProducts(query)
            .Data.Select((dto) => dto.ToProductPreview());

        await useCases
            .GetSuggestedProducts.Invoke(query)
            .Do(resource =>
            {
                if (resource != null)
                {
                    results.Add(resource);
                }
            })
            .LastOrDefaultAsync();

        var loading = results
            .OfType<Resource<List<ProductPreview>>
            .Loading>()
            .FirstOrDefault();

        loading.Should().NotBeNull();
        loading.Data?.Should().BeEmpty();

        var error = results
            .OfType<Resource<List<ProductPreview>>
            .Error>()
            .FirstOrDefault();

        error.Should().BeNull();

        var success = results
            .OfType<Resource<List<ProductPreview>>
            .Success>()
            .FirstOrDefault();

        success.Should().NotBeNull();
        success.Data?.Should().NotBeEmpty();
        success?.Data?.Should().BeEquivalentTo(correctSuggestions);
    }
    [Fact]
    public async Task Test_getSuggestedProducts_useCase_should_give_no_suggestion_when_passing_random_non_existing_product_title()
    {
        string query = "some random text input";
        var results = new List<Resource<List<ProductPreview>>>();

        await useCases
            .GetSuggestedProducts.Invoke(query)
            .Do(resource =>
            {
                if (resource != null)
                {
                    results.Add(resource);
                }
            })
            .LastOrDefaultAsync();

        var loading = results.OfType<Resource<List<ProductPreview>>.Loading>().FirstOrDefault();
        loading.Should().NotBeNull();
        loading.Data?.Should().BeEmpty();

        var success = results.OfType<Resource<List<ProductPreview>>.Success>().FirstOrDefault();
        success.Should().NotBeNull();
        success.Data?.Should().BeEmpty();

        var error = results.OfType<Resource<List<ProductPreview>>.Error>().FirstOrDefault();
        error.Should().BeNull();
    }

    [Fact]
    public async Task Test_searchProducts_useCase_should_give_non_empty_products_matching_the_search_query()
    {
        string query = "s";
        int page = 1;
        List<ProductPreview> correctData =
        [
            .. MockData
                .SearchPaginationResponse(query: query)
                .Data.Select((dto) => dto.ToProductPreview()),
        ];

        var results = new List<Resource<PaginationResponse<ProductPreview>>>();

        await useCases
           .SearchProducts.Invoke(query: query, page: page)
           .Do(resource =>
           {
               if (resource != null)
               {
                   results.Add(resource);
               }
           })
           .LastOrDefaultAsync();

        var loading = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Loading>()
            .FirstOrDefault();
        loading.Should().NotBeNull();
        loading.Data?.Data.Should().BeEmpty();

        var error = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Error>()
            .FirstOrDefault();
        error.Should().BeNull();

        var success = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Success>()
            .FirstOrDefault();
        success.Should().NotBeNull();
        success.Data?.Data.Should().NotBeEmpty();
        success.Data?.Data.Should().BeEquivalentTo(correctData);
    }

    [Fact]
    public async Task Test_searchProducts_useCase_should_give_empty_products_for_non_existing_products()
    {
        string query = "some non existing product title";
        int page = 1;

        var results = new List<Resource<PaginationResponse<ProductPreview>>>();

        await useCases
            .SearchProducts.Invoke(query: query, page: page)
            .Do(resource =>
            {
                if (resource != null)
                {
                    results.Add(resource);
                }
            })
            .LastOrDefaultAsync();

        var loading = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Loading>()
            .FirstOrDefault();
        loading.Should().NotBeNull();
        loading.Data?.Data.Should().BeEmpty();

        var error = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Error>()
            .FirstOrDefault();
        error.Should().BeNull();

        var success = results
            .OfType<Resource<PaginationResponse<ProductPreview>>.Success>()
            .FirstOrDefault();
        success.Should().NotBeNull();
        success.Data?.Data.Should().BeEmpty();
    }
}
