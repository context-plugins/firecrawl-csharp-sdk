using System.Text.Json.Serialization;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record Screenshot
{
    /// <summary>
    /// Take a screenshot. The links will be in the response's <c>actions.screenshots</c> array.
    /// </summary>
    [JsonPropertyName("type")]
    public required Type1 Type { get; init; }

    /// <summary>
    /// Should the screenshot be full-page or viewport sized?
    /// </summary>
    [JsonPropertyName("fullPage")]
    public bool? FullPage { get; init; } = false;
}
