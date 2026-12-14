using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Validation;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record DataCrawlParamsPreviewResponse
{
    /// <summary>
    /// The URL to crawl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// URL patterns to include
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includePaths")]
    public IReadOnlyList<string>? IncludePaths { get; init; }

    /// <summary>
    /// URL patterns to exclude
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludePaths")]
    public IReadOnlyList<string>? ExcludePaths { get; init; }

    /// <summary>
    /// Maximum crawl depth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxDepth")]
    public int? MaxDepth { get; init; }

    /// <summary>
    /// Maximum discovery depth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxDiscoveryDepth")]
    public int? MaxDiscoveryDepth { get; init; }

    /// <summary>
    /// Whether to crawl the entire domain
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crawlEntireDomain")]
    public bool? CrawlEntireDomain { get; init; }

    /// <summary>
    /// Whether to allow external links
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowExternalLinks")]
    public bool? AllowExternalLinks { get; init; }

    /// <summary>
    /// Whether to allow subdomains
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowSubdomains")]
    public bool? AllowSubdomains { get; init; }

    /// <summary>
    /// Sitemap handling strategy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sitemap")]
    public SitemapData? Sitemap { get; init; }

    /// <summary>
    /// Whether to ignore query parameters
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoreQueryParameters")]
    public bool? IgnoreQueryParameters { get; init; }

    /// <summary>
    /// Whether robots.txt rules are ignored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoreRobotsTxt")]
    public bool? IgnoreRobotsTxt { get; init; }

    /// <summary>
    /// Custom User-Agent string used for robots.txt evaluation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("robotsUserAgent")]
    public string? RobotsUserAgent { get; init; }

    /// <summary>
    /// Whether to deduplicate similar URLs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deduplicateSimilarURLs")]
    public bool? DeduplicateSimilarUrLs { get; init; }

    /// <summary>
    /// Delay between requests in milliseconds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delay")]
    public double? Delay { get; init; }

    /// <summary>
    /// Maximum number of pages to crawl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataCrawlParamsPreviewResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && IncludePaths.ValueEquals(other.IncludePaths)
            && ExcludePaths.ValueEquals(other.ExcludePaths)
            && MaxDepth.ValueEquals(other.MaxDepth)
            && MaxDiscoveryDepth.ValueEquals(other.MaxDiscoveryDepth)
            && CrawlEntireDomain.ValueEquals(other.CrawlEntireDomain)
            && AllowExternalLinks.ValueEquals(other.AllowExternalLinks)
            && AllowSubdomains.ValueEquals(other.AllowSubdomains)
            && Sitemap.ValueEquals(other.Sitemap)
            && IgnoreQueryParameters.ValueEquals(other.IgnoreQueryParameters)
            && IgnoreRobotsTxt.ValueEquals(other.IgnoreRobotsTxt)
            && RobotsUserAgent.ValueEquals(other.RobotsUserAgent)
            && DeduplicateSimilarUrLs.ValueEquals(other.DeduplicateSimilarUrLs)
            && Delay.ValueEquals(other.Delay)
            && Limit.ValueEquals(other.Limit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(IncludePaths);
        hash.AddValue(ExcludePaths);
        hash.AddValue(MaxDepth);
        hash.AddValue(MaxDiscoveryDepth);
        hash.AddValue(CrawlEntireDomain);
        hash.AddValue(AllowExternalLinks);
        hash.AddValue(AllowSubdomains);
        hash.AddValue(Sitemap);
        hash.AddValue(IgnoreQueryParameters);
        hash.AddValue(IgnoreRobotsTxt);
        hash.AddValue(RobotsUserAgent);
        hash.AddValue(DeduplicateSimilarUrLs);
        hash.AddValue(Delay);
        hash.AddValue(Limit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
