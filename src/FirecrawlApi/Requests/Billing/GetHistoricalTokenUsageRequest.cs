namespace FirecrawlApi.Requests.Billing;

/// <summary>
/// The inputs of the GetHistoricalTokenUsage operation.
/// </summary>
public sealed record GetHistoricalTokenUsageRequest
{
    /// <summary>
    /// Get historical token usage by API key
    /// </summary>
    public bool ByApiKey { get; init; } = false;
}
