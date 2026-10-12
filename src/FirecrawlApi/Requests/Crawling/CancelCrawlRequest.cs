using System;

namespace FirecrawlApi.Requests.Crawling;

/// <summary>
/// The inputs of the CancelCrawl operation.
/// </summary>
public sealed record CancelCrawlRequest
{
    /// <summary>
    /// The ID of the crawl job
    /// </summary>
    public required Guid Id { get; init; }
}
