using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Mock;
using CoreUI.Theme;
using ProductFeature.Presentation.Screen;
using WishlistFeature.Presentation.Screen;

namespace Features.PreviewHost.Common;

public partial class PreviewViewModel : ObservableValidator
{
    [ObservableProperty]
    ProductState pState = ProductState.Empty;

    [ObservableProperty]
    User authenticatedUser = MockData.UserDTO.ToUser();

    [ObservableProperty]
    string searchQuery = string.Empty;

    [ObservableProperty]
    private bool isSearching = false;

    [ObservableProperty]
    private bool isDarkTheme = false;

    [NotifyCanExecuteChangedFor(nameof(DeleteWishlistItemCommand))]
    [ObservableProperty]
    private WishlistManagerState wishlistManagerState = WishlistManagerState.Empty;

    public Action<string>? OnWishlistItemDeleteSuccess;
    public Action<string>? OnWishlistItemDeleteError;

    public bool CanDeleteWishlistItem
        => WishlistManagerState.SelectedWishlistItem != null;

    readonly List<ProductPreview> products = MockData
        .ProductsPaginationResponse
        .ToPaginationResponse((dto) => dto.ToProductPreview())
        .Data;

    public readonly Product product = MockData
        .SunGlassesProductResponse
        .Data
        .ToProduct();

    private bool CanToggleWishlist => AuthenticatedUser != null;

    public PreviewViewModel()
    {
        LoadInitialData();
    }

    public void OnProductEvent(ProductEvent e)
    {
        switch (e)
        {
            case LoadProduct:
                GetProduct();
                break;

            case SearchProducts:
                OnSearchProducts();
                break;
            default:
                break;
        }
    }

    private void OnSearchProducts()
    {
        PState = PState with
        {
            IsPageLoading = true,
            NavigationItems = ["Home", "Search"],
            SearchResult = []
        };
        var products = MockData
            .SearchPaginationResponse(SearchQuery)
            .Data
            .Select((item) => item.ToProductPreview())
            .ToList();
        _ = Task.Run(async () =>
        {
            await Task.Delay(2000);

            PState = PState with
            {
                SearchResult = [.. products],
                IsPageLoading = false
            };

        });
    }

    private void GetProduct()
    {
        PState = PState with { IsPageLoading = true };

        _ = Task.Run(async () =>
        {
            await Task.Delay(2000);

            PState = PState with
            {
                Product = MockData.SunGlassesProductResponse.Data.ToProduct(),
                IsPageLoading = false,
            };
        });
    }

    private async void LoadInitialData()
    {
        PState = PState with { IsPageLoading = true };
        await Task.Delay(2000);
        PState = PState with
        {
            Products = [.. products],
            CurrentPage = 1,
            LastPage = 1,
            IsPageLoading = false,
        };
    }

    [RelayCommand]
    private void OnNextPage()
    {
        _ = Task.Run(async () =>
        {
            PState = PState with
            {
                IsPageLoading = true,
            };

            await Task.Delay(2000);

            PState = PState with
            {
                Products = [.. products],
                CurrentPage = PState.CurrentPage + 1,
                LastPage = PState.CurrentPage + 1,
                IsPageLoading = false,
            };
        });
    }

    [RelayCommand(CanExecute = nameof(CanToggleWishlist))]
    public void OnToggleWishlist(long? productId)
    {
        if (productId == null)
            return;

        var modifiedList = AuthenticatedUser.Wishlist.ToList();

        var exists = modifiedList.FirstOrDefault(w => w.ProductId == productId);

        if (exists is not null)
            modifiedList.Remove(exists);
        else
            modifiedList.Add(new WishlistItem
            {
                Id = MockData.InsertedWishlistItemId,
                ProductId = productId.Value
            });

        AuthenticatedUser = AuthenticatedUser with
        {
            Wishlist = modifiedList
        };
    }

    partial void OnSearchQueryChanged(string value)
    {
        IsSearching = true;

        Task.Delay(500)
            .ContinueWith(
            _ =>
            {
                PState = PState with
                {
                    SuggestedProducts = [
                        .. MockData
                            .SuggestedProducts(value)
                            .Data
                            .Select(item => item.ToProductPreview())

                    ]
                };

                IsSearching = false;
            },
            TaskScheduler.FromCurrentSynchronizationContext()
        );
    }

    internal void Clear()
    {
        SearchQuery = string.Empty;
        PState = PState with
        {
            SuggestedProducts = []
        };
    }

    [RelayCommand]
    private void OnSwitchTheme()
    {
        if (IsDarkTheme)
        {
            ThemeSwitcher.ApplyLightTheme();
            IsDarkTheme = false;
        }
        else
        {
            ThemeSwitcher.ApplyDarkTheme();
            IsDarkTheme = true;
        }
    }

    public void OnWishlistEvent(WishlistManagerScreenEvent e)
    {
        switch (e)
        {
            case GetWishlistItems getWishlistItems:
                OnGetWishlistItems(getWishlistItems.OnError);
                break;

            case SetSelectedWishlistItem setSelected:
                OnSetSelectedWishlistItem(setSelected.Item);
                break;
        }
    }

    private void OnSetSelectedWishlistItem(WishlistItem item)
    {
        WishlistManagerState = WishlistManagerState with { SelectedWishlistItem = item };
    }

    private void OnGetWishlistItems(Action onError)
    {
        WishlistManagerState = WishlistManagerState with { IsPageLoading = true };

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(1500);
                App.Current.Dispatcher.Invoke(() =>
                {
                    WishlistManagerState.Wishlist.Clear();
                    WishlistManagerState = WishlistManagerState with
                    {
                        IsPageLoading = false,
                        Wishlist = [.. MockData.UserDTO.ToUser().Wishlist],
                    };
                });
            }
            catch
            {
                onError?.Invoke();
                WishlistManagerState = WishlistManagerState with { IsPageLoading = false };
            }
        });
    }

    [RelayCommand(CanExecute = nameof(CanDeleteWishlistItem))]
    private async Task DeleteWishlistItem(long? userId)
    {
        if (WishlistManagerState.SelectedWishlistItem is null)
            return;

        try
        {
            WishlistItem? item = WishlistManagerState.Wishlist.FirstOrDefault(i =>
                i.ProductId == WishlistManagerState.SelectedWishlistItem.ProductId
            );

            if (item is not null)
            {
                await Task.Delay(1500);

                WishlistManagerState.Wishlist.Remove(item);

                OnWishlistItemDeleteSuccess?.Invoke(
                    WishlistManagerState.SelectedWishlistItem.ProductDetail?.Title ?? ""
                );

                WishlistManagerState = WishlistManagerState with { SelectedWishlistItem = null };

                OnGetWishlistItems(() =>
                {
                    OnWishlistItemDeleteError?.Invoke(
                        WishlistManagerState.SelectedWishlistItem?.ProductDetail?.Title ?? ""
                    );
                });
            }
        }
        catch
        {
            OnWishlistItemDeleteError?.Invoke(
                WishlistManagerState.SelectedWishlistItem?.ProductDetail?.Title ?? ""
            );
        }
    }
}
