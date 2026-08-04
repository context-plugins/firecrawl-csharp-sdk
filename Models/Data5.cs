using System.Text.Json.Serialization;

namespace FirecrawlApi.Models;

public record Data5
{
    /// <summary>
    /// Number of tokens remaining for the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remaining_tokens")]
    public double? RemainingTokens { get; init; }
}
