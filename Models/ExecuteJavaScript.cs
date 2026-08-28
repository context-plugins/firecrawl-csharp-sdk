using System.Text.Json.Serialization;
using Firecrawl.Core.Models;
using Firecrawl.Models.Enums;

namespace Firecrawl.Models;

public record ExecuteJavaScript
{
    /// <summary>
    /// Execute JavaScript code on the page
    /// </summary>
    [JsonPropertyName("type")]
    public required Type26 Type { get; init; }

    /// <summary>
    /// JavaScript code to execute
    /// </summary>
    [JsonPropertyName("script")]
    public required string Script { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
