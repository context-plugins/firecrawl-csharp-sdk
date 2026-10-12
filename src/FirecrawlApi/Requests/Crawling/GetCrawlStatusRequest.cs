using System;

namespace FirecrawlApi.Requests.Crawling;

/// <summary>
/// The inputs of the GetCrawlStatus operation.
/// </summary>
public sealed record GetCrawlStatusRequest
{
    /// <summary>
    /// The ID of the crawl job
    /// </summary>
    public required Guid Id { get; init; }
}
