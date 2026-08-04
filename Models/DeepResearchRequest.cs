using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record DeepResearchRequest
{
    /// <summary>
    /// The query to research
    /// </summary>
    [JsonPropertyName("query")]
    public required string Query { get; init; }

    /// <summary>
    /// Maximum depth of research iterations
    /// </summary>
    [JsonPropertyName("maxDepth")]
    [Minimum(1)]
    [Maximum(12)]
    public int? MaxDepth { get; init; } = 7;

    /// <summary>
    /// Time limit in seconds
    /// </summary>
    [JsonPropertyName("timeLimit")]
    [Minimum(30)]
    [Maximum(600)]
    public int? TimeLimit { get; init; } = 300;

    /// <summary>
    /// Maximum number of URLs to analyze
    /// </summary>
    [JsonPropertyName("maxUrls")]
    [Minimum(1)]
    [Maximum(1000)]
    public int? MaxUrls { get; init; } = 20;

    /// <summary>
    /// The prompt to use for the final analysis. Useful to format the final analysis markdown in a specific way.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisPrompt")]
    public string? AnalysisPrompt { get; init; }

    /// <summary>
    /// The system prompt to use for the research agent. Useful to steer the research agent to a specific direction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemPrompt")]
    public string? SystemPrompt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formats")]
    public IReadOnlyList<Format1>? Formats { get; init; }

    /// <summary>
    /// Options for JSON output
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jsonOptions")]
    public JsonOptions1? JsonOptions { get; init; }
}
