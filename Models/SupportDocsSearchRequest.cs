using System.Text.Json.Serialization;
using Firecrawl.Core.Models;

namespace Firecrawl.Models;

public record SupportDocsSearchRequest
{
    /// <summary>
    /// Documentation question to answer.
    /// </summary>
    [JsonPropertyName("question")]
    public required string Question { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
