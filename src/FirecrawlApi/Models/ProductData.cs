using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// Product information extracted from the page if <c>product</c> is in <c>formats</c>. Includes title, brand, category, description, and variants. Pricing, availability, and images live on each variant.
/// </summary>
public record ProductData
{
    /// <summary>
    /// The product title.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The product brand or manufacturer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand")]
    public string? Brand { get; init; }

    /// <summary>
    /// The product category, optionally as a breadcrumb path (e.g. 'Electronics &gt; Audio &gt; Headphones').
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// The canonical URL of the product page.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The product description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Product variants (e.g. different colors or sizes).
    /// </summary>
    [JsonPropertyName("variants")]
    public required IReadOnlyList<Variant> Variants
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Brand.ValueEquals(other.Brand)
            && Category.ValueEquals(other.Category)
            && Url.ValueEquals(other.Url)
            && Description.ValueEquals(other.Description)
            && Variants.ValueEquals(other.Variants)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Brand);
        hash.AddValue(Category);
        hash.AddValue(Url);
        hash.AddValue(Description);
        hash.AddValue(Variants);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
