using System;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the GetMonitorCheck operation.
/// </summary>
public sealed record GetMonitorCheckRequest
{
    /// <summary>
    /// The monitor ID
    /// </summary>
    public required Guid MonitorId { get; init; }

    /// <summary>
    /// The monitor check ID
    /// </summary>
    public required Guid CheckId { get; init; }

    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 25;

    /// <summary>
    /// Number of page results to skip. Use the <c>next</c> URL from the previous response for pagination.
    /// </summary>
    [Minimum(0)]
    public int Skip { get; init; } = 0;

    public StatusSame? Status { get; init; }
}
