using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Scrape
{
    /// <summary>
    /// Scrape the current page content, returns the url and the html.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "scrape";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
