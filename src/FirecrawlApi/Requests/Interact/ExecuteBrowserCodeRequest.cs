using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Interact;

/// <summary>
/// The inputs of the ExecuteBrowserCode operation.
/// </summary>
public sealed record ExecuteBrowserCodeRequest
{
    /// <summary>
    /// The interact session ID
    /// </summary>
    public required string SessionId { get; init; }

    public required InteractExecuteRequest Body { get; init; }
}
