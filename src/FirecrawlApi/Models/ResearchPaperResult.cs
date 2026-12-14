using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record ResearchPaperResult
{
    /// <summary>
    /// Canonical paper id, or web:&lt;url&gt; for SERP-discovered display results.
    /// </summary>
    [JsonPropertyName("paperId")]
    public required string PaperId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Preferred cite/fetch id such as arxiv:&lt;id&gt;, pmid:&lt;id&gt;, pmcid:&lt;id&gt;, or doi:&lt;id&gt;.
    /// </summary>
    [JsonPropertyName("primaryId")]
    public required string PrimaryId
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

    [JsonPropertyName("score")]
    public required double Score { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signals")]
    public ResearchPaperSignals? Signals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResearchPaperResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaperId.ValueEquals(other.PaperId)
            && PrimaryId.ValueEquals(other.PrimaryId)
            && Ids.ValueEquals(other.Ids)
            && Title.ValueEquals(other.Title)
            && Abstract.ValueEquals(other.Abstract)
            && Score.ValueEquals(other.Score)
            && Signals.ValueEquals(other.Signals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaperId);
        hash.AddValue(PrimaryId);
        hash.AddValue(Ids);
        hash.AddValue(Title);
        hash.AddValue(Abstract);
        hash.AddValue(Score);
        hash.AddValue(Signals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
