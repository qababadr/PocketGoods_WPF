using System.Collections.ObjectModel;

namespace Core.Domain.Model;

public record User
{
    public required long Id { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public DateTime? EmailVerifiedAt { get; set; }

    public required List<WishlistItem> Wishlist { get; set; }

    public int WishlistCount => Wishlist.Count;

    public ObservableCollection<long> ProductsIdFromWishlist
        => [.. Wishlist.Select(item => item.ProductId)];


    public override string ToString()
    {
        string wishlistStr = Wishlist != null ? $"[{string.Join(", ", Wishlist)}]" : "[]";

        return $"User "
            + $"{{ Id = {Id}, "
            + $"Name = {Name},"
            + $" Email = {Email},"
            + $" EmailVerifiedAt = {EmailVerifiedAt},"
            + $" Wishlist = {wishlistStr}, "
            + $"WishlistCount = {WishlistCount}"
            + $" }}";
    }
}
