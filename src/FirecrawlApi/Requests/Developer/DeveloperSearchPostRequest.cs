using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Developer;

/// <summary>
/// The inputs of the DeveloperSearchPost operation.
/// </summary>
public sealed record DeveloperSearchPostRequest
{
    public required SearchDeveloperRequest Body { get; init; }
}
