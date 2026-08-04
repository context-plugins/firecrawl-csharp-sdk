using System.Text.Json.Serialization;

namespace FirecrawlApi.Models;

public record Data4
{
    /// <summary>
    /// Number of credits remaining for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remaining_credits")]
    public double? RemainingCredits { get; init; }
}
