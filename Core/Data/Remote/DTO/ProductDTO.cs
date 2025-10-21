using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO;

public record ProductDTO
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public double Price { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("media")]
    public ImageDTO[] Media { get; set; } = [];

    public static ProductDTO Empty => new()
    {
        Id = 0,
        Title = string.Empty,
        Category = string.Empty,
        Price = 0,
        Quantity = 0,
        Description = string.Empty,
        Media = []
    };
}
