using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the ListMonitors operation.
/// </summary>
public sealed record ListMonitorsRequest
{
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 25;

    [Minimum(0)]
    public int Offset { get; init; } = 0;
}
