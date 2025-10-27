using Core.Domain.Model;

namespace WishlistFeature.Presentation.Screen;

public abstract record WishlistManagerScreenEvent;

public sealed record GetWishlistItems(Action OnError) : WishlistManagerScreenEvent;

public sealed record SetSelectedWishlistItem(WishlistItem Item) : WishlistManagerScreenEvent;

public sealed record ResetBreadcrumbNavigation : WishlistManagerScreenEvent;
