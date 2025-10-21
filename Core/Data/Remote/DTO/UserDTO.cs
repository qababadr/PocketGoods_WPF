using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO;

public record UserDTO
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("email_verified_at")]
    public string? EmailVerifiedAt { get; set; } = null;

    [JsonPropertyName("wishlist")]
    public WishlistItemDTO[] Wishlist { get; set; } = [];

    public static UserDTO Empty()
    {
        return new UserDTO
        {
            Id = 0,
            Name = string.Empty,
            Email = string.Empty,
            EmailVerifiedAt = null,
            Wishlist = []
        };
    }
}
