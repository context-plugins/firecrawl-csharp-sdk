using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Item
{
    /// <summary>
    /// The item identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The item name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The item description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Item images.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyList<ImagesItem>? Images { get; init; }

    /// <summary>
    /// The price of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceItem? Price { get; init; }

    /// <summary>
    /// The availability of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availability")]
    public AvailabilityItem? Availability { get; init; }

    /// <summary>
    /// Dietary tags for the item (e.g. ['vegetarian']).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dietary")]
    public IReadOnlyList<string>? Dietary { get; init; }

    /// <summary>
    /// The item's calorie count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calories")]
    public double? Calories { get; init; }

    /// <summary>
    /// Option/modifier groups for the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optionGroups")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? OptionGroups
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    /// <summary>
    /// Merchant-specific identifiers for the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identifiers")]
    public Identifiers? Identifiers { get; init; }

    /// <summary>
    /// The canonical URL of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// The URL the item was extracted from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceUrl")]
    public string? SourceUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Item? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Images.ValueEquals(other.Images)
            && Price.ValueEquals(other.Price)
            && Availability.ValueEquals(other.Availability)
            && Dietary.ValueEquals(other.Dietary)
            && Calories.ValueEquals(other.Calories)
            && OptionGroups.ValueEquals(other.OptionGroups)
            && Identifiers.ValueEquals(other.Identifiers)
            && Url.ValueEquals(other.Url)
            && SourceUrl.ValueEquals(other.SourceUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Images);
        hash.AddValue(Price);
        hash.AddValue(Availability);
        hash.AddValue(Dietary);
        hash.AddValue(Calories);
        hash.AddValue(OptionGroups);
        hash.AddValue(Identifiers);
        hash.AddValue(Url);
        hash.AddValue(SourceUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
