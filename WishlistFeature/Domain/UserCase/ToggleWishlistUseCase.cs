using WishlistFeature.Domain.Repository;

namespace WishlistFeature.Domain.UseCase;

public sealed class ToggleWishlistUseCase(IWishlistRepository repository)
{
    public async Task<long> Invoke(long productId, long userId)
        => await repository.ToggleWishlist(productId, userId);

}
