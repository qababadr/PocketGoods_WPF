using Core.Domain.Model;
using System.Collections.ObjectModel;

namespace WishlistFeature.Presentation.Screen;

public record WishlistManagerState
{
    public bool IsPageLoading { get; init; } = true;
    public ObservableCollection<WishlistItem> Wishlist { get; init; } = [];
    public List<string> NavigationItems { get; init; }
        = ["Home", "My Wishlist"];
    public WishlistItem? SelectedWishlistItem { get; init; } = null;
    public bool IsEmptyWishlist => !IsPageLoading && Wishlist.Count == 0;
    public static WishlistManagerState Empty => new();
}
