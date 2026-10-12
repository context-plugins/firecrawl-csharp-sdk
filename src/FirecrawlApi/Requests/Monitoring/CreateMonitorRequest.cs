using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Monitoring;

/// <summary>
/// The inputs of the CreateMonitor operation.
/// </summary>
public sealed record CreateMonitorRequest
{
    public required MonitorCreateRequest Body { get; init; }
}
