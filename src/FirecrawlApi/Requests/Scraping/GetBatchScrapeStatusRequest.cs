using System;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the GetBatchScrapeStatus operation.
/// </summary>
public sealed record GetBatchScrapeStatusRequest
{
    /// <summary>
    /// The ID of the batch scrape job
    /// </summary>
    public required Guid Id { get; init; }
}
