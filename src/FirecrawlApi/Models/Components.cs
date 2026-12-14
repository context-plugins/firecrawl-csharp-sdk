using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// UI component styles.
/// </summary>
public record Components
{
    /// <summary>
    /// Primary button styles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buttonPrimary")]
    public ButtonPrimary? ButtonPrimary { get; init; }

    /// <summary>
    /// Secondary button styles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buttonSecondary")]
    public ButtonSecondary? ButtonSecondary { get; init; }

    /// <summary>
    /// Input field styles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public IReadOnlyDictionary<string, JsonElement>? Input
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Components? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ButtonPrimary.ValueEquals(other.ButtonPrimary)
            && ButtonSecondary.ValueEquals(other.ButtonSecondary)
            && Input.ValueEquals(other.Input)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ButtonPrimary);
        hash.AddValue(ButtonSecondary);
        hash.AddValue(Input);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
