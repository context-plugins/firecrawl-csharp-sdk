using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Mapping;

/// <summary>
/// The inputs of the MapUrls operation.
/// </summary>
public sealed record MapUrlsRequest
{
    public required MapRequest Body { get; init; }
}
