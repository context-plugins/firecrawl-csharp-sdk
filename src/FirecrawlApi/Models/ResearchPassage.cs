using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record ResearchPassage
{
    /// <summary>
    /// In-body passage text. May include markdown tables.
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Dense similarity score for the passage.
    /// </summary>
    [JsonPropertyName("score")]
    public required double Score { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
