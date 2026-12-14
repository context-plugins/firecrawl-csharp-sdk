using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Models;

public record ResearchSimilarPapersResponse
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("results")]
    public required IReadOnlyList<ResearchPaperResult> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("poolSize")]
    [Minimum(0)]
    public required int PoolSize { get; init; }

    [JsonPropertyName("truncated")]
    public required bool Truncated { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResearchSimilarPapersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Results.ValueEquals(other.Results)
            && PoolSize.ValueEquals(other.PoolSize)
            && Truncated.ValueEquals(other.Truncated)
            && Note.ValueEquals(other.Note)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Results);
        hash.AddValue(PoolSize);
        hash.AddValue(Truncated);
        hash.AddValue(Note);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
