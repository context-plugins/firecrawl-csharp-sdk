using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record Scrape
{
    /// <summary>
    /// Scrape the current page content, returns the url and the html.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeScrape Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
