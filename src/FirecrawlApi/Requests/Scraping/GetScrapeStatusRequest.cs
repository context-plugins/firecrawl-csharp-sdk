using System;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the GetScrapeStatus operation.
/// </summary>
public sealed record GetScrapeStatusRequest
{
    /// <summary>
    /// The ID of the job
    /// </summary>
    public required Guid JobId { get; init; }
}
