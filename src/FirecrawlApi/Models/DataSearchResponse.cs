using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models;

/// <summary>
/// The search results. The arrays available will depend on the sources you specified in the request. By default, the <c>web</c> array will be returned.
/// </summary>
public record DataSearchResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("web")]
    public IReadOnlyList<WebData>? Web { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyList<ImagesData>? Images { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("news")]
    public IReadOnlyList<NewsData>? News { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataSearchResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Web.ValueEquals(other.Web)
            && Images.ValueEquals(other.Images)
            && News.ValueEquals(other.News)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Web);
        hash.AddValue(Images);
        hash.AddValue(News);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
