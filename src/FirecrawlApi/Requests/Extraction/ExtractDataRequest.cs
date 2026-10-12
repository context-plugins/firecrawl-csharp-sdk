using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Extraction;

/// <summary>
/// The inputs of the ExtractData operation.
/// </summary>
public sealed record ExtractDataRequest
{
    public required ExtractRequest Body { get; init; }
}
