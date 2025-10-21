using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO.Pagination;

public record PaginationLinksDTO
{
    [JsonPropertyName("first")]
    public string First { get; set; } = null!;

    [JsonPropertyName("last")]
    public string Last { get; set; } = null!;

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("prev")]
    public string? Prev { get; set; }
}
