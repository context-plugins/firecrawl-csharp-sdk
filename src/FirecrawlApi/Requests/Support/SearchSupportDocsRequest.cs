using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Support;

/// <summary>
/// The inputs of the SearchSupportDocs operation.
/// </summary>
public sealed record SearchSupportDocsRequest
{
    public required SupportDocsSearchRequest Body { get; init; }
}
