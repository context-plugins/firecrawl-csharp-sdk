using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.ThreatProtection;

/// <summary>
/// The inputs of the UpdateThreatProtection operation.
/// </summary>
public sealed record UpdateThreatProtectionRequest
{
    public required TeamThreatProtectionRequest Body { get; init; }
}
