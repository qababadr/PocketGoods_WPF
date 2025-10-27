using Core.Domain.Model;

namespace WishlistFeature.Domain.Repository;

public interface IWishlistRepository
{
    public Task<long> ToggleWishlist(long productId, long userId);

    Task<WishlistItem[]> GetEntireWishlist();
}
