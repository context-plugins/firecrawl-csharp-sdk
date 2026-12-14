using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record SupportDocsSearchRequest
{
    /// <summary>
    /// Documentation question to answer.
    /// </summary>
    [JsonPropertyName("question")]
    public required string Question
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
