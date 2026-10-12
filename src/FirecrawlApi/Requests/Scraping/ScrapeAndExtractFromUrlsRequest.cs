using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the ScrapeAndExtractFromUrls operation.
/// </summary>
public sealed record ScrapeAndExtractFromUrlsRequest
{
    public required BatchScrapeRequest Body { get; init; }
}
