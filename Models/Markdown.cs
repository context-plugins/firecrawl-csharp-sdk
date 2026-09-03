using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Markdown
{
    [JsonPropertyName("type")]
    public string Type { get; } = "markdown";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
