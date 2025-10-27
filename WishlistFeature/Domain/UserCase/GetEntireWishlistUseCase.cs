using Core.Domain.Model;
using WishlistFeature.Domain.Repository;

namespace WishlistFeature.Domain.UseCase;

public sealed class GetEntireWishlistUseCase(IWishlistRepository repository)
{
    public Task<WishlistItem[]> Invoke()
        => repository.GetEntireWishlist();
}
