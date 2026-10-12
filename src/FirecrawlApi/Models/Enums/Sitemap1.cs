using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Sitemap handling strategy
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sitemap1>))]
public sealed record Sitemap1 : OpenStringEnum<Sitemap1>
{
    private Sitemap1(string value) : base(value)
    {
    }

    public static readonly Sitemap1 Skip = new("skip");

    public static readonly Sitemap1 Include = new("include");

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
