using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Interact;

/// <summary>
/// The inputs of the CreateBrowserSession operation.
/// </summary>
public sealed record CreateBrowserSessionRequest
{
    public required InteractRequest Body { get; init; }
}
