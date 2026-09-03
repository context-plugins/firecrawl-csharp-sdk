using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record ExecuteJavaScript
{
    /// <summary>
    /// Execute JavaScript code on the page
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "executeJavascript";

    /// <summary>
    /// JavaScript code to execute
    /// </summary>
    [JsonPropertyName("script")]
    public required string Script { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
