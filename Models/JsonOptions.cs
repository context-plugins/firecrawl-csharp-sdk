using System.Text.Json.Serialization;

namespace FirecrawlApi.Models;

/// <summary>
/// JSON options object
/// </summary>
public record JsonOptions
{
    /// <summary>
    /// The schema to use for the extraction (Optional). Must conform to <see href="https://json-schema.org/">JSON Schema</see>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public object? Schema { get; init; }

    /// <summary>
    /// The system prompt to use for the extraction (Optional)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemPrompt")]
    public string? SystemPrompt { get; init; }

    /// <summary>
    /// The prompt to use for the extraction without a schema (Optional)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prompt")]
    public string? Prompt { get; init; }
}
