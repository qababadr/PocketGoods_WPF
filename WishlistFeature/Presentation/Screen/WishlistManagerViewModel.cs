using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Domain.Model;
using Core.Util.Dispatcher;
using WishlistFeature.Domain.UseCase;

namespace WishlistFeature.Presentation.Screen;

public partial class WishlistManagerViewModel(
    WishlistUseCases useCases,
    IDispatcher dispatcher
) : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DeleteWishlistItemCommand))]
    private WishlistManagerState state = WishlistManagerState.Empty;

    public bool CanDeleteWishlistItem => State.SelectedWishlistItem != null;

    public Action<string>? OnWishlistItemDeleteSuccess;

    public Action<string>? OnWishlistItemDeleteError;

    public void OnEvent(WishlistManagerScreenEvent e)
    {
        switch (e)
        {
            case GetWishlistItems getWishlistItems:
                OnGetWishlistItems(getWishlistItems.OnError);
                break;

            case SetSelectedWishlistItem setSelectedWishlistItem:
                OnSetSelectedWishlistItem(setSelectedWishlistItem.Item);
                break;

            case ResetBreadcrumbNavigation:
                OnResetBreadcrumbNavigation();
                break;
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteWishlistItem))]
    private async Task DeleteWishlistItem(long? userId)
    {
        if (State.SelectedWishlistItem is null || userId is null)
            return;

        try
        {
            await useCases.ToggleWishlist.Invoke(
                State.SelectedWishlistItem.ProductId,
                userId.Value
            );

            OnWishlistItemDeleteSuccess?.Invoke(
                State.SelectedWishlistItem.ProductDetail?.Title ?? ""
            );

            State = State with { SelectedWishlistItem = null };
        }
        catch
        {
            OnWishlistItemDeleteError?.Invoke(
                State.SelectedWishlistItem?.ProductDetail?.Title ?? ""
            );
        }
        finally
        {
            OnGetWishlistItems(() =>
            {
                OnWishlistItemDeleteError?.Invoke(
                    State.SelectedWishlistItem?.ProductDetail?.Title ?? ""
                );
            });
        }
    }

    private void OnResetBreadcrumbNavigation()
    {
        State = State with
        {
            NavigationItems = ["Home", "My Wishlist"]
        };
    }

    private void OnSetSelectedWishlistItem(WishlistItem item)
    {
        State = State with
        {
            SelectedWishlistItem = item
        };
    }

    private void OnGetWishlistItems(Action onError)
    {
        dispatcher.InvokeAsync(async () =>
        {
            State = State with
            {
                IsPageLoading = true,
                Wishlist = []
            };

            try
            {
                WishlistItem[] items = await useCases.GetEntireWishlist.Invoke();

                State = State with
                {
                    IsPageLoading = false,
                    Wishlist = [.. items]
                };
            }
            catch
            {
                State = State with
                {
                    IsPageLoading = false
                };
                onError();
            }
        });
    }
}
