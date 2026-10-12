using System;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the DeleteMonitor operation.
/// </summary>
public sealed record DeleteMonitorRequest
{
    /// <summary>
    /// The monitor ID
    /// </summary>
    public required Guid MonitorId { get; init; }
}
