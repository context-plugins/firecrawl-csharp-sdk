using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record MonitorPageJudgment
{
    /// <summary>
    /// Whether the changed page is meaningful for the monitor goal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meaningful")]
    public bool? Meaningful { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    public Confidence? Confidence { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Goal-relevant changes selected by the judge from the page diff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meaningfulChanges")]
    public IReadOnlyList<MeaningfulChange>? MeaningfulChanges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MonitorPageJudgment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Meaningful.ValueEquals(other.Meaningful)
            && Confidence.ValueEquals(other.Confidence)
            && Reason.ValueEquals(other.Reason)
            && MeaningfulChanges.ValueEquals(other.MeaningfulChanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Meaningful);
        hash.AddValue(Confidence);
        hash.AddValue(Reason);
        hash.AddValue(MeaningfulChanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
