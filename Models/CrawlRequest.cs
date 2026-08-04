using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Validation;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Models;

public record CrawlRequest
{
    /// <summary>
    /// The base URL to start crawling from
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    /// <summary>
    /// URL pathname regex patterns that exclude matching URLs from the crawl. For example, if you set "excludePaths": ["blog/.*"] for the base URL firecrawl.dev, any results matching that pattern will be excluded, such as https://www.firecrawl.dev/blog/firecrawl-launch-week-1-recap.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludePaths")]
    public IReadOnlyList<string>? ExcludePaths { get; init; }

    /// <summary>
    /// URL pathname regex patterns that include matching URLs in the crawl. Only the paths that match the specified patterns will be included in the response. For example, if you set "includePaths": ["blog/.*"] for the base URL firecrawl.dev, only results matching that pattern will be included, such as https://www.firecrawl.dev/blog/firecrawl-launch-week-1-recap.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includePaths")]
    public IReadOnlyList<string>? IncludePaths { get; init; }

    /// <summary>
    /// Maximum depth to crawl relative to the base URL. Basically, the max number of slashes the pathname of a scraped URL may contain.
    /// </summary>
    [JsonPropertyName("maxDepth")]
    public int? MaxDepth { get; init; } = 10;

    /// <summary>
    /// Maximum depth to crawl based on discovery order. The root site and sitemapped pages has a discovery depth of 0. For example, if you set it to 1, and you set ignoreSitemap, you will only crawl the entered URL and all URLs that are linked on that page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxDiscoveryDepth")]
    public int? MaxDiscoveryDepth { get; init; }

    /// <summary>
    /// Ignore the website sitemap when crawling
    /// </summary>
    [JsonPropertyName("ignoreSitemap")]
    public bool? IgnoreSitemap { get; init; } = false;

    /// <summary>
    /// Do not re-scrape the same path with different (or none) query parameters
    /// </summary>
    [JsonPropertyName("ignoreQueryParameters")]
    public bool? IgnoreQueryParameters { get; init; } = false;

    /// <summary>
    /// Maximum number of pages to crawl. Default limit is 10000.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; init; } = 10000;

    /// <summary>
    /// Allows the crawler to follow internal links to sibling or parent URLs, not just child paths.
    /// <para>
    /// false: Only crawls deeper (child) URLs.
    /// → e.g. /features/feature-1 → /features/feature-1/tips ✅
    /// → Won't follow /pricing or / ❌
    /// </para>
    /// <para>
    /// true: Crawls any internal links, including siblings and parents.
    /// → e.g. /features/feature-1 → /pricing, /, etc. ✅
    /// </para>
    /// <para>
    /// Use true for broader internal coverage beyond nested paths.
    /// </para>
    /// </summary>
    [JsonPropertyName("allowBackwardLinks")]
    public bool? AllowBackwardLinks { get; init; } = false;

    /// <summary>
    /// Allows the crawler to follow links to external websites.
    /// </summary>
    [JsonPropertyName("allowExternalLinks")]
    public bool? AllowExternalLinks { get; init; } = false;

    /// <summary>
    /// Delay in seconds between scrapes. This helps respect website rate limits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delay")]
    public double? Delay { get; init; }

    /// <summary>
    /// A webhook specification object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public Webhook1? Webhook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrapeOptions")]
    public ScrapeOptions? ScrapeOptions { get; init; }
}
