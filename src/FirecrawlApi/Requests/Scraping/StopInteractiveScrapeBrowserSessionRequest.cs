using System;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the StopInteractiveScrapeBrowserSession operation.
/// </summary>
public sealed record StopInteractiveScrapeBrowserSessionRequest
{
    /// <summary>
    /// The scrape job ID
    /// </summary>
    public required Guid JobId { get; init; }
}
