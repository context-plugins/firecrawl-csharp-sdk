using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// Extract best-quality video from supported video URLs, e.g. YouTube. Returns a signed GCS URL.
/// </summary>
public record Video
{
    [JsonPropertyName("type")]
    public string Type { get; } = "video";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
