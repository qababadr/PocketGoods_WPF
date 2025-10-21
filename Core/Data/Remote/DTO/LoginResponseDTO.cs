using System.Text.Json.Serialization;

namespace Core.Data.Remote.DTO;

public record LoginResponseDTO
{
    [JsonPropertyName("user")]
    public required UserDTO User { get; set; }

    [JsonPropertyName("token")]
    public required string Token { get; set; }
}
