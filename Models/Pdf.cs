using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Pdf
{
    [JsonPropertyName("type")]
    public string Type { get; } = "pdf";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
