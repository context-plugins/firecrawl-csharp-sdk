using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Specifies the type of proxy to use.
/// <list type="bullet">
///   <item><description><b>basic</b>: Proxies for scraping sites with none to basic anti-bot solutions. Fast and usually works.</description></item>
///   <item><description><b>enhanced</b>: Enhanced proxies for scraping sites with advanced anti-bot solutions. Slower, but more reliable on certain sites. Billed at the same credit cost as basic.</description></item>
///   <item><description><b>auto</b>: Firecrawl will automatically retry scraping with enhanced proxies if the basic proxy fails. Enhanced proxies carry no credit surcharge, so either way only the regular cost is billed.</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Proxy>))]
public sealed record Proxy : OpenStringEnum<Proxy>
{
    private Proxy(string value) : base(value)
    {
    }

    public static readonly Proxy Basic = new("basic");

    public static readonly Proxy Enhanced = new("enhanced");

    public static readonly Proxy Auto = new("auto");

    public TResult Match<TResult>(Func<TResult> onBasic,
        Func<TResult> onEnhanced,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Enhanced => onEnhanced(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onEnhanced, Action onAuto, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Enhanced) onEnhanced();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
