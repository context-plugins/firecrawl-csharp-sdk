using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Branding
{
    [JsonPropertyName("type")]
    public string Type { get; } = "branding";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
