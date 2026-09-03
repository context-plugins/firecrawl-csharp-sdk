using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Html
{
    [JsonPropertyName("type")]
    public string Type { get; } = "html";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
