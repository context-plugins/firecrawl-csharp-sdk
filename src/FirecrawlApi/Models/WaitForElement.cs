using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record WaitForElement
{
    /// <summary>
    /// Wait for a specific element to appear
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeWaitForElement Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// CSS selector to wait for
    /// </summary>
    [JsonPropertyName("selector")]
    public required string Selector
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
