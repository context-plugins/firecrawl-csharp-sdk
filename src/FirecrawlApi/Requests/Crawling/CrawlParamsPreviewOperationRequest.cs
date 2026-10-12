using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Crawling;

/// <summary>
/// The inputs of the CrawlParamsPreview operation.
/// </summary>
public sealed record CrawlParamsPreviewOperationRequest
{
    public required CrawlParamsPreviewRequest Body { get; init; }
}
