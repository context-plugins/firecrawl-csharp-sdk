using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record RawHtml
{
    [JsonPropertyName("type")]
    public string Type { get; } = "rawHtml";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
