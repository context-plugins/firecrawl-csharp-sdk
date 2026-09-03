using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Product
{
    [JsonPropertyName("type")]
    public string Type { get; } = "product";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
