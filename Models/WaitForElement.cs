using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record WaitForElement
{
    /// <summary>
    /// Wait for a specific element to appear
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "wait";

    /// <summary>
    /// CSS selector to wait for
    /// </summary>
    [JsonPropertyName("selector")]
    public required string Selector { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
