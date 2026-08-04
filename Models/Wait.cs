using System.Text.Json.Serialization;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record Wait
{
    /// <summary>
    /// Wait for a specified amount of milliseconds
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeModel Type { get; init; }

    /// <summary>
    /// Number of milliseconds to wait
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("milliseconds")]
    [Minimum(1)]
    public int? Milliseconds { get; init; }

    /// <summary>
    /// Query selector to find the element by
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selector")]
    public string? Selector { get; init; }
}
