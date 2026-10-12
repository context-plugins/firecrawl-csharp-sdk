using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Support;

/// <summary>
/// The inputs of the AskSupportAgent operation.
/// </summary>
public sealed record AskSupportAgentRequest
{
    public required SupportAskRequest Body { get; init; }
}
