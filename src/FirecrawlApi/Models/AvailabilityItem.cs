using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// The availability of the item.
/// </summary>
public record AvailabilityItem
{
    /// <summary>
    /// Whether the item is available.
    /// </summary>
    [JsonPropertyName("inStock")]
    public required bool InStock { get; init; }

    /// <summary>
    /// Human-readable availability text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
