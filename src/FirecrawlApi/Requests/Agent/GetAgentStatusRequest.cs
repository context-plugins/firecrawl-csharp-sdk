using System;

namespace FirecrawlApi.Requests.Agent;

/// <summary>
/// The inputs of the GetAgentStatus operation.
/// </summary>
public sealed record GetAgentStatusRequest
{
    /// <summary>
    /// The ID of the agent job
    /// </summary>
    public required Guid JobId { get; init; }
}
