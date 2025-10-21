using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO.Pagination;

public record SearchPaginationResponseDTO<T>
{
    [JsonPropertyName("data")]
    public required T[] Data { get; set; }

    [JsonPropertyName("last_page")]
    public required int LastPage { get; set; }
}

