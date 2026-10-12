using System;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the GetMonitor operation.
/// </summary>
public sealed record GetMonitorRequest
{
    /// <summary>
    /// The monitor ID
    /// </summary>
    public required Guid MonitorId { get; init; }
}
