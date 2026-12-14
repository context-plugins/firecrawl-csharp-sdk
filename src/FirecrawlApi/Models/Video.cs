using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

/// <summary>
/// Extract best-quality video from supported video URLs, e.g. YouTube. Returns a signed GCS URL.
/// </summary>
public record Video
{
    [JsonPropertyName("type")]
    public required TypeVideo Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
