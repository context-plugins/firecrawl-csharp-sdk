using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Sitemap handling strategy
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SitemapData>))]
public sealed class SitemapData : OpenStringEnum<SitemapData>
{
    private SitemapData(string value) : base(value)
    {
    }

    public static readonly SitemapData Skip = new("skip");

    public static readonly SitemapData Include = new("include");

    public TResult Match<TResult>(Func<TResult> onSkip, Func<TResult> onInclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Skip => onSkip(),
            _ when this == Include => onInclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onSkip, Action onInclude, Action<string> otherwise)
    {
        if (this == Skip) onSkip();
        else if (this == Include) onInclude();
        else otherwise(Value);
    }
}
