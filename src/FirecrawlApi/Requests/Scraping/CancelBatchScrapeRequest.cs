using System;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the CancelBatchScrape operation.
/// </summary>
public sealed record CancelBatchScrapeRequest
{
    /// <summary>
    /// The ID of the batch scrape job
    /// </summary>
    public required Guid Id { get; init; }
}
