using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// Spacing and layout information.
/// </summary>
public record Spacing
{
    /// <summary>
    /// Base spacing unit in pixels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseUnit")]
    public int? BaseUnit { get; init; }

    /// <summary>
    /// Default border radius.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("borderRadius")]
    public string? BorderRadius { get; init; }

    /// <summary>
    /// Padding values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("padding")]
    public IReadOnlyDictionary<string, JsonElement>? Padding
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Margin values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("margins")]
    public IReadOnlyDictionary<string, JsonElement>? Margins
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Spacing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BaseUnit.ValueEquals(other.BaseUnit)
            && BorderRadius.ValueEquals(other.BorderRadius)
            && Padding.ValueEquals(other.Padding)
            && Margins.ValueEquals(other.Margins)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BaseUnit);
        hash.AddValue(BorderRadius);
        hash.AddValue(Padding);
        hash.AddValue(Margins);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
