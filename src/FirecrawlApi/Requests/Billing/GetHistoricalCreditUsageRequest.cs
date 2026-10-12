namespace FirecrawlApi.Requests.Billing;

/// <summary>
/// The inputs of the GetHistoricalCreditUsage operation.
/// </summary>
public sealed record GetHistoricalCreditUsageRequest
{
    /// <summary>
    /// Get historical credit usage by API key
    /// </summary>
    public bool ByApiKey { get; init; } = false;
}
