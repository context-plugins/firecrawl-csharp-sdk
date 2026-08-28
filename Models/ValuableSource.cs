using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Firecrawl.Core.Models;
using Firecrawl.Core.Validation;
using Firecrawl.Core.Validation.Attributes;

namespace Firecrawl.Models;

public record ValuableSource
{
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    [MaxLength(1000)]
    public string? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
