using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record FeedbackErrorResponseError
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("error")]
    public required string Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feedbackErrorCode")]
    public string? FeedbackErrorCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Details
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FeedbackErrorResponseError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Error.ValueEquals(other.Error)
            && FeedbackErrorCode.ValueEquals(other.FeedbackErrorCode)
            && Details.ValueEquals(other.Details)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Error);
        hash.AddValue(FeedbackErrorCode);
        hash.AddValue(Details);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
