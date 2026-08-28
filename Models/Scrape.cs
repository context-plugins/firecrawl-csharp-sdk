using System.Text.Json.Serialization;
using Firecrawl.Core.Models;
using Firecrawl.Models.Enums;

namespace Firecrawl.Models;

public record Scrape
{
    /// <summary>
    /// Scrape the current page content, returns the url and the html.
    /// </summary>
    [JsonPropertyName("type")]
    public required Type25 Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
