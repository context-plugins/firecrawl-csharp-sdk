using System.Text.Json.Serialization;

namespace FirecrawlApi.Models;

public record Font
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("family")]
    public string? Family { get; init; }
}
