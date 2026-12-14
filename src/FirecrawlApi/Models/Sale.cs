using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// Sale/discount information for the variant, present when the variant is discounted.
/// </summary>
public record Sale
{
    /// <summary>
    /// The original (pre-discount) price of the variant.
    /// </summary>
    [JsonPropertyName("originalPrice")]
    public required OriginalPrice OriginalPrice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
