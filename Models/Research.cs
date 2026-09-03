using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Research
{
    [JsonPropertyName("type")]
    public string Type { get; } = "research";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
