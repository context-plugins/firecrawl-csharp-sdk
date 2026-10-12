namespace FirecrawlApi.Requests.Interact;

/// <summary>
/// The inputs of the DeleteBrowserSession operation.
/// </summary>
public sealed record DeleteBrowserSessionRequest
{
    /// <summary>
    /// The interact session ID
    /// </summary>
    public required string SessionId { get; init; }
}
