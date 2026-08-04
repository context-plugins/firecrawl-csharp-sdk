using System.Text.Json.Serialization;

namespace FirecrawlApi.Models;

public record Data7
{
    /// <summary>
    /// The generated LLMs.txt content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("llmstxt")]
    public string? Llmstxt { get; init; }

    /// <summary>
    /// The full text content when showFullText is true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("llmsfulltxt")]
    public string? Llmsfulltxt { get; init; }
}
