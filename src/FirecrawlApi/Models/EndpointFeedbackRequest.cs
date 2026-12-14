using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Validation;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record EndpointFeedbackRequest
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

    [JsonPropertyName("endpoint")]
    public required Endpoint Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("jobId")]
    public required Guid JobId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issues")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Issues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    [MaxLength(4000)]
    public string? Note { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pageNumbers")]
    [MaxLength(100)]
    public IReadOnlyList<int>? PageNumbers { get; init; }

    /// <summary>
    /// Small endpoint-specific metadata object. Must be 8KB or smaller; do not include full endpoint results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EndpointFeedbackRequest? other)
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
            && Endpoint.ValueEquals(other.Endpoint)
            && JobId.ValueEquals(other.JobId)
            && Issues.ValueEquals(other.Issues)
            && Tags.ValueEquals(other.Tags)
            && Note.ValueEquals(other.Note)
            && Url.ValueEquals(other.Url)
            && PageNumbers.ValueEquals(other.PageNumbers)
            && Metadata.ValueEquals(other.Metadata)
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
        hash.AddValue(Endpoint);
        hash.AddValue(JobId);
        hash.AddValue(Issues);
        hash.AddValue(Tags);
        hash.AddValue(Note);
        hash.AddValue(Url);
        hash.AddValue(PageNumbers);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
