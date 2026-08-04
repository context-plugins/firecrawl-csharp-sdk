using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Models.AnyOf;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record BatchScrapeRequest
{
    [JsonPropertyName("urls")]
    public required IReadOnlyList<string> Urls { get; init; }

    /// <summary>
    /// A webhook specification object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public Webhook? Webhook { get; init; }

    /// <summary>
    /// If invalid URLs are specified in the urls array, they will be ignored. Instead of them failing the entire request, a batch scrape using the remaining valid URLs will be created, and the invalid URLs will be returned in the invalidURLs field of the response.
    /// </summary>
    [JsonPropertyName("ignoreInvalidURLs")]
    public bool? IgnoreInvalidUrls { get; init; } = false;

    /// <summary>
    /// Formats to include in the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formats")]
    public IReadOnlyList<Format>? Formats { get; init; }

    /// <summary>
    /// Only return the main content of the page excluding headers, navs, footers, etc.
    /// </summary>
    [JsonPropertyName("onlyMainContent")]
    public bool? OnlyMainContent { get; init; } = true;

    /// <summary>
    /// Tags to include in the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeTags")]
    public IReadOnlyList<string>? IncludeTags { get; init; }

    /// <summary>
    /// Tags to exclude from the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludeTags")]
    public IReadOnlyList<string>? ExcludeTags { get; init; }

    /// <summary>
    /// Returns a cached version of the page if it is younger than this age in milliseconds. If a cached version of the page is older than this value, the page will be scraped. If you do not need extremely fresh data, enabling this can speed up your scrapes by 500%. Defaults to 0, which disables caching.
    /// </summary>
    [JsonPropertyName("maxAge")]
    public int? MaxAge { get; init; } = 0;

    /// <summary>
    /// Headers to send with the request. Can be used to send cookies, user-agent, etc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public object? Headers { get; init; }

    /// <summary>
    /// Specify a delay in milliseconds before fetching the content, allowing the page sufficient time to load.
    /// </summary>
    [JsonPropertyName("waitFor")]
    public int? WaitFor { get; init; } = 0;

    /// <summary>
    /// Set to true if you want to emulate scraping from a mobile device. Useful for testing responsive pages and taking mobile screenshots.
    /// </summary>
    [JsonPropertyName("mobile")]
    public bool? Mobile { get; init; } = false;

    /// <summary>
    /// Skip TLS certificate verification when making requests
    /// </summary>
    [JsonPropertyName("skipTlsVerification")]
    public bool? SkipTlsVerification { get; init; } = false;

    /// <summary>
    /// Timeout in milliseconds for the request
    /// </summary>
    [JsonPropertyName("timeout")]
    public int? Timeout { get; init; } = 30000;

    /// <summary>
    /// Controls how PDF files are processed during scraping. When true, the PDF content is extracted and converted to markdown format, with billing based on the number of pages (1 credit per page). When false, the PDF file is returned in base64 encoding with a flat rate of 1 credit total.
    /// </summary>
    [JsonPropertyName("parsePDF")]
    public bool? ParsePdf { get; init; } = true;

    /// <summary>
    /// JSON options object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jsonOptions")]
    public JsonOptions? JsonOptions { get; init; }

    /// <summary>
    /// Actions to perform on the page before grabbing the content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<ActionModel>? Actions { get; init; }

    /// <summary>
    /// Location settings for the request. When specified, this will use an appropriate proxy if available and emulate the corresponding language and timezone settings. Defaults to 'US' if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public Location? Location { get; init; }

    /// <summary>
    /// Removes all base 64 images from the output, which may be overwhelmingly long. The image's alt text remains in the output, but the URL is replaced with a placeholder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeBase64Images")]
    public bool? RemoveBase64Images { get; init; }

    /// <summary>
    /// Enables ad-blocking and cookie popup blocking.
    /// </summary>
    [JsonPropertyName("blockAds")]
    public bool? BlockAds { get; init; } = true;

    /// <summary>
    /// Specifies the type of proxy to use.
    /// <list type="bullet">
    ///   <item><description><b>basic</b>: Proxies for scraping sites with none to basic anti-bot solutions. Fast and usually works.</description></item>
    ///   <item><description><b>enhanced</b>: Enhanced proxies for scraping sites with advanced anti-bot solutions. Slower, but more reliable on certain sites. Costs up to 5 credits per request.</description></item>
    ///   <item><description><b>auto</b>: Firecrawl will automatically retry scraping with enhanced proxies if the basic proxy fails. If the retry with enhanced is successful, 5 credits will be billed for the scrape. If the first attempt with basic is successful, only the regular cost will be billed.</description></item>
    /// </list>
    /// <para>
    /// If you do not specify a proxy, Firecrawl will default to basic.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxy")]
    public Proxy? Proxy { get; init; }

    /// <summary>
    /// Options for change tracking (Beta). Only applicable when 'changeTracking' is included in formats. The 'markdown' format must also be specified when using change tracking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changeTrackingOptions")]
    public ChangeTrackingOptions? ChangeTrackingOptions { get; init; }

    /// <summary>
    /// If true, the page will be stored in the Firecrawl index and cache. Setting this to false is useful if your scraping activity may have data protection concerns. Using some parameters associated with sensitive scraping (actions, headers) will force this parameter to be false.
    /// </summary>
    [JsonPropertyName("storeInCache")]
    public bool? StoreInCache { get; init; } = true;
}
