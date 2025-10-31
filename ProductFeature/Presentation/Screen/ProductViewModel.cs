using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Domain.Model;
using Core.Domain.Model.Pagination;
using Core.Util.Api;
using ProductFeature.Domain.UseCase;

namespace ProductFeature.Presentation.Screen;

public partial class ProductViewModel(
    ProductUseCases useCases
) : ObservableObject
{
    [ObservableProperty]
    private ProductState state = ProductState.Empty;

    [ObservableProperty]
    private string searchQuery = string.Empty;

    public bool CanSearch => !string.IsNullOrWhiteSpace(SearchQuery);

    public void OnEvent(ProductEvent e)
    {
        switch (e)
        {
            case GetProducts getProducts:
                GetProductsCommand.Execute(getProducts.Page);
                break;

            case LoadProduct loadProduct:
                OnLoadProduct(loadProduct.ProductId, loadProduct.OnError);
                break;

            case SearchProducts searchProducts:
                SearchProductsCommand.Execute(searchProducts.Page);
                break;

            case ClearSearch:
                ClearSearchCommand.Execute(null);
                break;

            case ResetBreadcrumbNavigation:
                State = State with { NavigationItems = ["Home", "Product"] };
                break;

            case SetCurrentBreadcrumbNavigation breadcrumbNavigation:
                State = State with
                {
                    NavigationItems = ["Home", breadcrumbNavigation.CurrentDestination],
                };
                break;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSearch))]
    private void OnSearchSuggestions()
    {
        Task.Delay(500)
            .ContinueWith(_ =>
            {
                useCases
                    .GetSuggestedProducts
                    .Invoke(query: SearchQuery)
                    .Subscribe(resource =>
                    {
                        switch (resource)
                        {
                            case Resource<List<ProductPreview>>.Loading:
                                State = State with { IsSearching = true };
                                break;

                            case Resource<List<ProductPreview>>.Success successState:
                                State = State with
                                {
                                    IsSearching = false,
                                    SuggestedProducts = [.. successState.Data ?? []],
                                };
                                break;

                            case Resource<List<ProductPreview>>.Error:
                                State = State with { IsSearching = false };
                                break;

                            default:
                                State = State with { IsSearching = false };
                                break;
                        }
                    });
            }, TaskScheduler.FromCurrentSynchronizationContext());
    }

    private void OnLoadProduct(long productId, Action<Exception?> onError)
    {
        useCases
            .GetProduct
            .Invoke(productId)
            .Subscribe(resource =>
            {
                switch (resource)
                {
                    case Resource<Product?>.Loading loadingState:
                        State = State with
                        {
                            IsPageLoading = true,
                            Product = loadingState.Data
                        };
                        break;

                    case Resource<Product?>.Success successState:
                        State = State with
                        {
                            IsPageLoading = false,
                            Product = successState.Data
                        };
                        break;

                    case Resource<Product?>.Error errorState:
                        State = State with { IsPageLoading = false };
                        onError(errorState.Exception);
                        break;

                    default:
                        State = State with { IsPageLoading = false };
                        break;
                }
            });
    }

    [RelayCommand]
    private void OnSearchProducts(int? page)
    {
        if (State.CurrentPage > State.LastPage
            || page == null || State.IsPageLoading)
            return;

        State.SearchResult.Clear();

        useCases
            .SearchProducts
            .Invoke(query: SearchQuery, page: page.Value)
            .Subscribe(resource =>
            {
                switch (resource)
                {
                    case Resource<PaginationResponse<ProductPreview>>.Loading:
                        State = State with
                        {
                            IsPageLoading = true,
                            CurrentPage = page.Value,
                            SearchResult = []
                        };
                        break;

                    case Resource<PaginationResponse<ProductPreview>>.Success response:
                        var responseData = response?.Data;
                        if (responseData != null)
                        {
                            State = State with
                            {
                                IsPageLoading = false,
                                SearchResult = [.. responseData.Data],
                                LastPage = responseData.LastPage
                            };
                        }
                        break;

                    case Resource<PaginationResponse<ProductPreview>>.Error error:
                        State = State with { IsPageLoading = false };
                        break;

                    default:
                        State = State with { IsPageLoading = false };
                        break;
                }
            });
    }

    [RelayCommand]
    private void OnGetProducts(int? page)
    {
        if (State.CurrentPage > State.LastPage
            || page == null
            || State.IsPageLoading)
            return;

        useCases
            .GetProducts
            .Invoke(page.Value)
            .Subscribe(resource =>
            {
                switch (resource)
                {
                    case Resource<PaginationResponse<ProductPreview>>.Loading:
                        State = State with
                        {
                            IsPageLoading = true,
                            CurrentPage = page.Value,
                            Products = [],
                        };
                        break;

                    case Resource<PaginationResponse<ProductPreview>>.Success response:
                        var responseData = resource?.Data;
                        if (responseData != null)
                        {
                            State = State with
                            {
                                IsPageLoading = false,
                                Products = [.. responseData.Data],
                                LastPage = responseData.LastPage,
                            };
                        }
                        break;

                    case Resource<PaginationResponse<ProductPreview>>.Error error:
                        State = State with { IsPageLoading = false };
                        break;

                    default:
                        State = State with { IsPageLoading = false };
                        break;
                }
            });
    }

    [RelayCommand]
    private void OnClearSearch()
    {
        SearchQuery = string.Empty;
        State = State with
        {
            IsSearching = false,
            SuggestedProducts = []
        };
    }

    [RelayCommand]
    private void OnNext()
        => State = State with { CurrentPage = State.CurrentPage + 1 };

    partial void OnSearchQueryChanged(string value)
    {
        if (SearchSuggestionsCommand.CanExecute(null))
            SearchSuggestionsCommand.Execute(null);
    }
}
