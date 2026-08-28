using System.Text.Json.Serialization;
using Firecrawl.Core.Models;

namespace Firecrawl.Models;

/// <summary>
/// The crawler options used for this crawl
/// </summary>
public record Options
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrapeOptions")]
    public ScrapeOptions? ScrapeOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
