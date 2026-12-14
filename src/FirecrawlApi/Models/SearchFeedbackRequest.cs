using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

/// <summary>
/// For 'good', include valuableSources. For 'partial', include valuableSources or missingContent. For 'bad', include missingContent or querySuggestions.
/// </summary>
public record SearchFeedbackRequest
{
    [JsonPropertyName("rating")]
    public required Rating Rating
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valuableSources")]
    [MaxLength(50)]
    public IReadOnlyList<ValuableSource>? ValuableSources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingContent")]
    [MaxLength(20)]
    public IReadOnlyList<MissingContent>? MissingContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("querySuggestions")]
    [MaxLength(2000)]
    public string? QuerySuggestions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("origin")]
    public string? Origin { get; init; } = "api";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integration")]
    public string? Integration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchFeedbackRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rating.ValueEquals(other.Rating)
            && ValuableSources.ValueEquals(other.ValuableSources)
            && MissingContent.ValueEquals(other.MissingContent)
            && QuerySuggestions.ValueEquals(other.QuerySuggestions)
            && Origin.ValueEquals(other.Origin)
            && Integration.ValueEquals(other.Integration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rating);
        hash.AddValue(ValuableSources);
        hash.AddValue(MissingContent);
        hash.AddValue(QuerySuggestions);
        hash.AddValue(Origin);
        hash.AddValue(Integration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
