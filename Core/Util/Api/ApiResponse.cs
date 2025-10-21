using System.Text.Json.Serialization;

namespace Core.Util.Api;

public class ApiResponse<T>
{
    [JsonPropertyName("data")]
    public required T Data { get; set; }
}
