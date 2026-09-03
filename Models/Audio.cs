using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// Extract audio (MP3) from supported video URLs, e.g. YouTube. Returns a signed GCS URL.
/// </summary>
public record Audio
{
    [JsonPropertyName("type")]
    public string Type { get; } = "audio";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
