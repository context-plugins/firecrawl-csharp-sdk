using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record News
{
    [JsonPropertyName("type")]
    public string Type { get; } = "news";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
