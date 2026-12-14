using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record ScreenshotScrapeOptions
{
    /// <summary>
    /// Take a screenshot. The links will be in the response's <c>actions.screenshots</c> array.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeScreenshotScrapeOptions Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to capture a full-page screenshot (ignores viewport.height) or limit to the current viewport.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullPage")]
    public bool? FullPage { get; init; } = false;

    /// <summary>
    /// The quality of the screenshot, from 1 to 100. 100 is the highest quality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quality")]
    public int? Quality { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("viewport")]
    public Viewport? Viewport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
