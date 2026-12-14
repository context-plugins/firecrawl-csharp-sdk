using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

/// <summary>
/// Branding information extracted from the page if <c>branding</c> is in <c>formats</c>. Includes colors, fonts, typography, spacing, components, and more.
/// </summary>
public record BrandingData
{
    /// <summary>
    /// The detected color scheme of the page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("colorScheme")]
    public ColorScheme? ColorScheme { get; init; }

    /// <summary>
    /// URL of the primary logo.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo")]
    public string? Logo { get; init; }

    /// <summary>
    /// Brand colors extracted from the page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("colors")]
    public Colors? Colors { get; init; }

    /// <summary>
    /// Array of font families used on the page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fonts")]
    public IReadOnlyList<Font>? Fonts { get; init; }

    /// <summary>
    /// Detailed typography information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typography")]
    public Typography? Typography { get; init; }

    /// <summary>
    /// Spacing and layout information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spacing")]
    public Spacing? Spacing { get; init; }

    /// <summary>
    /// UI component styles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("components")]
    public Components? Components { get; init; }

    /// <summary>
    /// Icon style information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icons")]
    public IReadOnlyDictionary<string, JsonElement>? Icons
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Brand images.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public ImagesBranding? Images { get; init; }

    /// <summary>
    /// Animation and transition settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("animations")]
    public IReadOnlyDictionary<string, JsonElement>? Animations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Layout configuration (grid, header/footer heights).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layout")]
    public IReadOnlyDictionary<string, JsonElement>? Layout
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Brand personality traits (tone, energy, target audience).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personality")]
    public IReadOnlyDictionary<string, JsonElement>? Personality
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrandingData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ColorScheme.ValueEquals(other.ColorScheme)
            && Logo.ValueEquals(other.Logo)
            && Colors.ValueEquals(other.Colors)
            && Fonts.ValueEquals(other.Fonts)
            && Typography.ValueEquals(other.Typography)
            && Spacing.ValueEquals(other.Spacing)
            && Components.ValueEquals(other.Components)
            && Icons.ValueEquals(other.Icons)
            && Images.ValueEquals(other.Images)
            && Animations.ValueEquals(other.Animations)
            && Layout.ValueEquals(other.Layout)
            && Personality.ValueEquals(other.Personality)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ColorScheme);
        hash.AddValue(Logo);
        hash.AddValue(Colors);
        hash.AddValue(Fonts);
        hash.AddValue(Typography);
        hash.AddValue(Spacing);
        hash.AddValue(Components);
        hash.AddValue(Icons);
        hash.AddValue(Images);
        hash.AddValue(Animations);
        hash.AddValue(Layout);
        hash.AddValue(Personality);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
