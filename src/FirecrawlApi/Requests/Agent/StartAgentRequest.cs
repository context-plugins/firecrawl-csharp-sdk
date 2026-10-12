using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Agent;

/// <summary>
/// The inputs of the StartAgent operation.
/// </summary>
public sealed record StartAgentRequest
{
    public required AgentRequest Body { get; init; }
}
