using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

/// <summary>
/// Find relevant source text from the page. Returns the selected text in the response <c>highlights</c> field.
/// </summary>
public record Highlights
{
    [JsonPropertyName("type")]
    public required TypeHighlights Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The text-selection query to run against the page. Maximum 10,000 characters.
    /// </summary>
    [JsonPropertyName("query")]
    [MaxLength(10000)]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
