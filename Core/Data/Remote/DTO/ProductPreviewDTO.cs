using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO;

public record ProductPreviewDTO
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public double Price { get; set; }

    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; } = null;
}
