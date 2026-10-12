using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the ScrapeAndExtractFromUrl operation.
/// </summary>
public sealed record ScrapeAndExtractFromUrlRequest
{
    public required ScrapeRequest Body { get; init; }
}
