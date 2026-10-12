using System;
using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the UpdateMonitor operation.
/// </summary>
public sealed record UpdateMonitorRequest
{
    /// <summary>
    /// The monitor ID
    /// </summary>
    public required Guid MonitorId { get; init; }

    public required MonitorUpdateRequest Body { get; init; }
}
