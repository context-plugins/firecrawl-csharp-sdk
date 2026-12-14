using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Requests.Account;

/// <summary>
/// The inputs of the GetActivity operation.
/// </summary>
public sealed record GetActivityRequest
{
    /// <summary>
    /// Filter by endpoint
    /// </summary>
    public EndpointGetActivity? Endpoint { get; init; }

    /// <summary>
    /// Maximum number of results per page
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Cursor for pagination. Use the cursor value from the previous response.
    /// </summary>
    public string? Cursor { get; init; }
}
