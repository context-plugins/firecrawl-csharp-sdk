using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Summary
{
    [JsonPropertyName("type")]
    public string Type { get; } = "summary";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
