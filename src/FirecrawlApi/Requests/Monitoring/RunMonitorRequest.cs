using System;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the RunMonitor operation.
/// </summary>
public sealed record RunMonitorRequest
{
    /// <summary>
    /// The monitor ID
    /// </summary>
    public required Guid MonitorId { get; init; }
}
