using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Links
{
    [JsonPropertyName("type")]
    public string Type { get; } = "links";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
