using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Menu
{
    [JsonPropertyName("type")]
    public string Type { get; } = "menu";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
