using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record ExecuteJavaScript
{
    /// <summary>
    /// Execute JavaScript code on the page
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeExecuteJavaScript Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// JavaScript code to execute
    /// </summary>
    [JsonPropertyName("script")]
    public required string Script
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
