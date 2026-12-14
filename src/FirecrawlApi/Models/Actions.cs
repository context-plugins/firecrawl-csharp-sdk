using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// Results of the actions specified in the <c>actions</c> parameter. Only present if the <c>actions</c> parameter was provided in the request
/// </summary>
public record Actions
{
    /// <summary>
    /// Screenshot URLs, in the same order as the screenshot actions provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("screenshots")]
    public IReadOnlyList<string>? Screenshots { get; init; }

    /// <summary>
    /// Scrape contents, in the same order as the scrape actions provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrapes")]
    public IReadOnlyList<ScrapeActions>? Scrapes { get; init; }

    /// <summary>
    /// JavaScript return values, in the same order as the executeJavascript actions provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("javascriptReturns")]
    public IReadOnlyList<JavascriptReturn>? JavascriptReturns { get; init; }

    /// <summary>
    /// PDFs generated, in the same order as the pdf actions provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pdfs")]
    public IReadOnlyList<string>? Pdfs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Actions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Screenshots.ValueEquals(other.Screenshots)
            && Scrapes.ValueEquals(other.Scrapes)
            && JavascriptReturns.ValueEquals(other.JavascriptReturns)
            && Pdfs.ValueEquals(other.Pdfs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Screenshots);
        hash.AddValue(Scrapes);
        hash.AddValue(JavascriptReturns);
        hash.AddValue(Pdfs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
