using System;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the ListMonitorChecks operation.
/// </summary>
public sealed record ListMonitorChecksRequest
{
    /// <summary>
    /// The monitor ID
    /// </summary>
    public required Guid MonitorId { get; init; }

    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 25;

    [Minimum(0)]
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Filter checks by status.
    /// </summary>
    public StatusQueued? Status { get; init; }
}
