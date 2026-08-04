using System.Text.Json.Serialization;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Models;

public record SearchRequest
{
    /// <summary>
    /// The search query
    /// </summary>
    [JsonPropertyName("query")]
    public required string Query { get; init; }

    /// <summary>
    /// Maximum number of results to return
    /// </summary>
    [JsonPropertyName("limit")]
    [Minimum(1)]
    [Maximum(100)]
    public int? Limit { get; init; } = 5;

    /// <summary>
    /// Time-based search parameter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tbs")]
    public string? Tbs { get; init; }

    /// <summary>
    /// Location parameter for search results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// Timeout in milliseconds
    /// </summary>
    [JsonPropertyName("timeout")]
    public int? Timeout { get; init; } = 60000;

    /// <summary>
    /// Excludes URLs from the search results that are invalid for other Firecrawl endpoints. This helps reduce errors if you are piping data from search into other Firecrawl API endpoints.
    /// </summary>
    [JsonPropertyName("ignoreInvalidURLs")]
    public bool? IgnoreInvalidUrls { get; init; } = false;

    /// <summary>
    /// Options for scraping search results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrapeOptions")]
    public ScrapeOptions1? ScrapeOptions { get; init; }
}
