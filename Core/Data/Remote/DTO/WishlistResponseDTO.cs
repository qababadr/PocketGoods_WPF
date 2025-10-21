using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO;

public record WishlistResponseDTO
{
    [JsonPropertyName("in_wishlist")]
    public required bool InWishlist { get; set; }

    [JsonPropertyName("wishlist_item_id")]
    public required long WishlistItemId { get; set; }

    [JsonPropertyName("product")]
    public ProductDTO? Product { get; set; } = null;
}
