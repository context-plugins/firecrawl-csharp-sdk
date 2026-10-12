using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Crawling;

/// <summary>
/// The inputs of the CrawlUrls operation.
/// </summary>
public sealed record CrawlUrlsRequest
{
    public required CrawlRequest Body { get; init; }
}
