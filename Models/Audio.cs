using System.Text.Json.Serialization;
using Firecrawl.Core.Models;
using Firecrawl.Models.Enums;

namespace Firecrawl.Models;

/// <summary>
/// Extract audio (MP3) from supported video URLs, e.g. YouTube. Returns a signed GCS URL.
/// </summary>
public record Audio
{
    [JsonPropertyName("type")]
    public required Type13 Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
