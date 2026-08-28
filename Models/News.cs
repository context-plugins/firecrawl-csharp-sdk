using System.Text.Json.Serialization;
using Firecrawl.Core.Models;
using Firecrawl.Models.Enums;

namespace Firecrawl.Models;

public record News
{
    [JsonPropertyName("type")]
    public required Type42 Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
