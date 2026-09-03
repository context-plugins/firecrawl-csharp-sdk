using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Models;

public record WaitByDuration
{
    /// <summary>
    /// Wait for a specified amount of milliseconds
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "wait";

    /// <summary>
    /// Number of milliseconds to wait
    /// </summary>
    [JsonPropertyName("milliseconds")]
    [Minimum(1)]
    public required int Milliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
