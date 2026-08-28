using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record ResearchPaperMetadataResponse
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("paper")]
    public required ResearchPaperMetadata Paper { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
