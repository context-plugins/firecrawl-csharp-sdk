using System.Text.Json.Serialization;
using FirecrawlApi.Core.Validation;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Models;

public record LlmstxtRequest
{
    /// <summary>
    /// The URL to generate LLMs.txt from
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    /// <summary>
    /// Maximum number of URLs to analyze
    /// </summary>
    [JsonPropertyName("maxUrls")]
    public int? MaxUrls { get; init; } = 2;

    /// <summary>
    /// Include full text content in the response
    /// </summary>
    [JsonPropertyName("showFullText")]
    public bool? ShowFullText { get; init; } = false;
}
