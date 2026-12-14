using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

public record ExtractRequest
{
    [JsonPropertyName("urls")]
    public required IReadOnlyList<string> Urls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Prompt to guide the extraction process
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prompt")]
    public string? Prompt { get; init; }

    /// <summary>
    /// Schema to define the structure of the extracted data. Must conform to <see href="https://json-schema.org/">JSON Schema</see>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public IReadOnlyDictionary<string, JsonElement>? Schema
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// When true, the extraction will use web search to find additional data
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableWebSearch")]
    public bool? EnableWebSearch { get; init; } = false;

    /// <summary>
    /// When true, sitemap.xml files will be ignored during website scanning
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoreSitemap")]
    public bool? IgnoreSitemap { get; init; } = false;

    /// <summary>
    /// When true, subdomains of the provided URLs will also be scanned
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeSubdomains")]
    public bool? IncludeSubdomains { get; init; } = true;

    /// <summary>
    /// When true, the sources used to extract the data will be included in the response as <c>sources</c> key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showSources")]
    public bool? ShowSources { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrapeOptions")]
    public ScrapeOptions? ScrapeOptions { get; init; }

    /// <summary>
    /// If invalid URLs are specified in the urls array, they will be ignored. Instead of them failing the entire request, an extract using the remaining valid URLs will be performed, and the invalid URLs will be returned in the invalidURLs field of the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoreInvalidURLs")]
    public bool? IgnoreInvalidUrLs { get; init; } = true;

    /// <summary>
    /// Per-request <see href="https://docs.firecrawl.dev/features/threat-protection">Threat Protection</see> override. Fields you provide replace the corresponding fields of your organization's policy for this request only; omitted fields keep their organization-level values. Requires Threat Protection to be enabled for your team (enterprise feature) — otherwise the request is rejected with a 403. If your organization has disabled request overrides, any request that includes this object is rejected with a 403. If Threat Protection is enforced for your team, <c>mode</c> may not be set to <c>off</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("threatProtection")]
    public ThreatProtectionOverride? ThreatProtection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExtractRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Urls.ValueEquals(other.Urls)
            && Prompt.ValueEquals(other.Prompt)
            && Schema.ValueEquals(other.Schema)
            && EnableWebSearch.ValueEquals(other.EnableWebSearch)
            && IgnoreSitemap.ValueEquals(other.IgnoreSitemap)
            && IncludeSubdomains.ValueEquals(other.IncludeSubdomains)
            && ShowSources.ValueEquals(other.ShowSources)
            && ScrapeOptions.ValueEquals(other.ScrapeOptions)
            && IgnoreInvalidUrLs.ValueEquals(other.IgnoreInvalidUrLs)
            && ThreatProtection.ValueEquals(other.ThreatProtection)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Urls);
        hash.AddValue(Prompt);
        hash.AddValue(Schema);
        hash.AddValue(EnableWebSearch);
        hash.AddValue(IgnoreSitemap);
        hash.AddValue(IncludeSubdomains);
        hash.AddValue(ShowSources);
        hash.AddValue(ScrapeOptions);
        hash.AddValue(IgnoreInvalidUrLs);
        hash.AddValue(ThreatProtection);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
