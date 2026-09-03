using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Images
{
    [JsonPropertyName("type")]
    public string Type { get; } = "images";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
