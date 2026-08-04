using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

/// <summary>
/// Options for scraping search results
/// </summary>
public record ScrapeOptions1
{
    /// <summary>
    /// Formats to include in the output
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formats")]
    public IReadOnlyList<Format2>? Formats { get; init; }
}
