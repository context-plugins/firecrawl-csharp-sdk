using System.Text.Json.Serialization;

namespace FirecrawlApi.Models;

public record Scrape500Error
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }
}
