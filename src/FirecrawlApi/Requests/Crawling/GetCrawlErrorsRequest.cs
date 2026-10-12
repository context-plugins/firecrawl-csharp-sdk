using System;

namespace FirecrawlApi.Requests.Crawling;

/// <summary>
/// The inputs of the GetCrawlErrors operation.
/// </summary>
public sealed record GetCrawlErrorsRequest
{
    /// <summary>
    /// The ID of the crawl job
    /// </summary>
    public required Guid Id { get; init; }
}
