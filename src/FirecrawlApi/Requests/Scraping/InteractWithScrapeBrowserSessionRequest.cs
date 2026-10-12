using System;
using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the InteractWithScrapeBrowserSession operation.
/// </summary>
public sealed record InteractWithScrapeBrowserSessionRequest
{
    /// <summary>
    /// The scrape job ID
    /// </summary>
    public required Guid JobId { get; init; }

    public required ScrapeInteractRequest Body { get; init; }
}
