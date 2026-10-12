using System;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the GetBatchScrapeErrors operation.
/// </summary>
public sealed record GetBatchScrapeErrorsRequest
{
    /// <summary>
    /// The ID of the batch scrape job
    /// </summary>
    public required Guid Id { get; init; }
}
