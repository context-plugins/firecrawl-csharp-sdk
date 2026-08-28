using System.Text.Json.Serialization;
using Firecrawl.Core.Models;
using Firecrawl.Models.Enums;

namespace Firecrawl.Models;

public record WaitForElement
{
    /// <summary>
    /// Wait for a specific element to appear
    /// </summary>
    [JsonPropertyName("type")]
    public required Type19 Type { get; init; }

    /// <summary>
    /// CSS selector to wait for
    /// </summary>
    [JsonPropertyName("selector")]
    public required string Selector { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
