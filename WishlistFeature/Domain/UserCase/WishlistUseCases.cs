namespace WishlistFeature.Domain.UseCase;

public sealed class WishlistUseCases(
    GetEntireWishlistUseCase getEntireWishlist,
    ToggleWishlistUseCase toggleWishlist
)
{
    public GetEntireWishlistUseCase GetEntireWishlist { get; } = getEntireWishlist;

    public ToggleWishlistUseCase ToggleWishlist { get; } = toggleWishlist;
}
