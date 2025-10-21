using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO;

public record ImageDTO
{
    [JsonPropertyName("uuid")]
    public string UUID { get; set; } = "";

    [JsonPropertyName("filename")]
    public string Filename { get; set; } = "";

    [JsonPropertyName("preview")]
    public string Preview { get; set; } = "";

    [JsonPropertyName("original")]
    public string Original { get; set; } = "";
}
