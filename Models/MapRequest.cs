using System.Text.Json.Serialization;
using FirecrawlApi.Core.Validation;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Models;

public record MapRequest
{
    /// <summary>
    /// The base URL to start crawling from
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    /// <summary>
    /// Search query to use for mapping. During the Alpha phase, the 'smart' part of the search functionality is limited to 1000 search results. However, if map finds more results, there is no limit applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("search")]
    public string? Search { get; init; }

    /// <summary>
    /// Ignore the website sitemap when crawling.
    /// </summary>
    [JsonPropertyName("ignoreSitemap")]
    public bool? IgnoreSitemap { get; init; } = true;

    /// <summary>
    /// Only return links found in the website sitemap
    /// </summary>
    [JsonPropertyName("sitemapOnly")]
    public bool? SitemapOnly { get; init; } = false;

    /// <summary>
    /// Include subdomains of the website
    /// </summary>
    [JsonPropertyName("includeSubdomains")]
    public bool? IncludeSubdomains { get; init; } = true;

    /// <summary>
    /// Maximum number of links to return
    /// </summary>
    [JsonPropertyName("limit")]
    [Maximum(30000)]
    public int? Limit { get; init; } = 5000;

    /// <summary>
    /// Timeout in milliseconds. There is no timeout by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeout")]
    public int? Timeout { get; init; }
}
