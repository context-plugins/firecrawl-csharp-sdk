using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

/// <summary>
/// Extract audio (MP3) from supported video URLs, e.g. YouTube. Returns a signed GCS URL.
/// </summary>
public record Audio
{
    [JsonPropertyName("type")]
    public required TypeAudio Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
