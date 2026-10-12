using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Search;

/// <summary>
/// The inputs of the SearchAndScrape operation.
/// </summary>
public sealed record SearchAndScrapeRequest
{
    public required SearchRequest Body { get; init; }
}
