using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Sitemap mode when mapping. If you set it to <c>skip</c>, the sitemap won't be used to find URLs. If you set it to <c>only</c>, only URLs that are in the sitemap will be returned. By default (<c>include</c>), the sitemap and other methods will be used together to find URLs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SitemapMapRequest>))]
public sealed class SitemapMapRequest : OpenStringEnum<SitemapMapRequest>
{
    private SitemapMapRequest(string value) : base(value)
    {
    }

    public static readonly SitemapMapRequest Skip = new("skip");

    public static readonly SitemapMapRequest Include = new("include");

    public static readonly SitemapMapRequest Only = new("only");

    public TResult Match<TResult>(Func<TResult> onSkip,
        Func<TResult> onInclude,
        Func<TResult> onOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Skip => onSkip(),
            _ when this == Include => onInclude(),
            _ when this == Only => onOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onSkip, Action onInclude, Action onOnly, Action<string> otherwise)
    {
        if (this == Skip) onSkip();
        else if (this == Include) onInclude();
        else if (this == Only) onOnly();
        else otherwise(Value);
    }
}
