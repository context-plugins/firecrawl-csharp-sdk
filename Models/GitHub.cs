using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record GitHub
{
    [JsonPropertyName("type")]
    public string Type { get; } = "github";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
