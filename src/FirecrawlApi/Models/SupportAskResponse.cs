using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record SupportAskResponse
{
    /// <summary>
    /// Diagnosis and recommended fix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer")]
    public string? Answer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    public Confidence? Confidence { get; init; }

    /// <summary>
    /// Machine-readable API parameters that may fix the issue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixParameters")]
    public IReadOnlyDictionary<string, JsonElement>? FixParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Validation result when the support agent tested or attempted a fix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validation")]
    public IReadOnlyDictionary<string, JsonElement>? Validation
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Present when the support agent is blocked or needs more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feedback")]
    public IReadOnlyDictionary<string, JsonElement>? Feedback
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Total support-agent execution time in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationMs")]
    public int? DurationMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SupportAskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Answer.ValueEquals(other.Answer)
            && Confidence.ValueEquals(other.Confidence)
            && FixParameters.ValueEquals(other.FixParameters)
            && Validation.ValueEquals(other.Validation)
            && Feedback.ValueEquals(other.Feedback)
            && DurationMs.ValueEquals(other.DurationMs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Answer);
        hash.AddValue(Confidence);
        hash.AddValue(FixParameters);
        hash.AddValue(Validation);
        hash.AddValue(Feedback);
        hash.AddValue(DurationMs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
