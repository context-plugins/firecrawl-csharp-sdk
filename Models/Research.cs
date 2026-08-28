using System.Text.Json.Serialization;
using Firecrawl.Core.Models;
using Firecrawl.Models.Enums;

namespace Firecrawl.Models;

public record Research
{
    [JsonPropertyName("type")]
    public required Type44 Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
