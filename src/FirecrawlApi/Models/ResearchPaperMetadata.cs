using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record ResearchPaperMetadata
{
    /// <summary>
    /// Canonical paper id.
    /// </summary>
    [JsonPropertyName("paperId")]
    public required string PaperId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Source identifiers grouped by namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ids")]
    public IReadOnlyDictionary<string, JsonElement>? Ids
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("abstract")]
    public required string Abstract
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Comma-joined author names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authors")]
    public string? Authors { get; init; }

    /// <summary>
    /// Paper categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categories")]
    public IReadOnlyList<string>? Categories { get; init; }

    /// <summary>
    /// Original creation date string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDate")]
    public string? CreatedDate { get; init; }

    /// <summary>
    /// Last-updated date string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateDate")]
    public string? UpdateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResearchPaperMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaperId.ValueEquals(other.PaperId)
            && Ids.ValueEquals(other.Ids)
            && Title.ValueEquals(other.Title)
            && Abstract.ValueEquals(other.Abstract)
            && Authors.ValueEquals(other.Authors)
            && Categories.ValueEquals(other.Categories)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && UpdateDate.ValueEquals(other.UpdateDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaperId);
        hash.AddValue(Ids);
        hash.AddValue(Title);
        hash.AddValue(Abstract);
        hash.AddValue(Authors);
        hash.AddValue(Categories);
        hash.AddValue(CreatedDate);
        hash.AddValue(UpdateDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
