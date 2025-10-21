using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO.Pagination;

public record PaginationResponseDTO<T>
{
    [JsonPropertyName("data")]
    public required T[] Data { get; set; }

    [JsonPropertyName("links")]
    public required PaginationLinksDTO Links { get; set; }

    [JsonPropertyName("meta")]
    public required PaginationMetaDTO Meta { get; set; }
}
