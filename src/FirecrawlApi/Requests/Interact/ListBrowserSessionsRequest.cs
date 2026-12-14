using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Requests.Interact;

/// <summary>
/// The inputs of the ListBrowserSessions operation.
/// </summary>
public sealed record ListBrowserSessionsRequest
{
    /// <summary>
    /// Filter sessions by status
    /// </summary>
    public StatusDestroyed? Status { get; init; }
}
