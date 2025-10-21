using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO;

public record WishlistItemDTO
{
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    [JsonPropertyName("product_id")]
    public required long ProductId { get; set; }

    [JsonPropertyName("product_detail")]
    public ProductDTO? ProductDetail { get; set; } = null;
}
