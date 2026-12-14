using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record Variant
{
    /// <summary>
    /// The variant identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The variant SKU.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sku")]
    public string? Sku { get; init; }

    /// <summary>
    /// The variant title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The variant option values (e.g. { "color": "Black" }).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("values")]
    public IReadOnlyDictionary<string, string>? Values
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The current price of the variant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public Price? Price { get; init; }

    /// <summary>
    /// Sale/discount information for the variant, present when the variant is discounted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sale")]
    public Sale? Sale { get; init; }

    /// <summary>
    /// The availability of the variant. Always present on a variant.
    /// </summary>
    [JsonPropertyName("availability")]
    public required Availability Availability
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Variant images.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyList<ImagesVariant>? Images { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Variant? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Sku.ValueEquals(other.Sku)
            && Title.ValueEquals(other.Title)
            && Values.ValueEquals(other.Values)
            && Price.ValueEquals(other.Price)
            && Sale.ValueEquals(other.Sale)
            && Availability.ValueEquals(other.Availability)
            && Images.ValueEquals(other.Images)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Sku);
        hash.AddValue(Title);
        hash.AddValue(Values);
        hash.AddValue(Price);
        hash.AddValue(Sale);
        hash.AddValue(Availability);
        hash.AddValue(Images);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
