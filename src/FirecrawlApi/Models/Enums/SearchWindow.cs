using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Recency filter — only consider results published within this window.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SearchWindow>))]
public sealed record SearchWindow : OpenStringEnum<SearchWindow>
{
    private SearchWindow(string value) : base(value)
    {
    }

    public static readonly SearchWindow _5M = new("5m");

    public static readonly SearchWindow _15M = new("15m");

    public static readonly SearchWindow _1H = new("1h");

    public static readonly SearchWindow _6H = new("6h");

    public static readonly SearchWindow _24H = new("24h");

    public static readonly SearchWindow _7D = new("7d");

    public TResult Match<TResult>(Func<TResult> on_5M,
        Func<TResult> on_15M,
        Func<TResult> on_1H,
        Func<TResult> on_6H,
        Func<TResult> on_24H,
        Func<TResult> on_7D,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _5M => on_5M(),
            _ when this == _15M => on_15M(),
            _ when this == _1H => on_1H(),
            _ when this == _6H => on_6H(),
            _ when this == _24H => on_24H(),
            _ when this == _7D => on_7D(),
            _ => otherwise(Value)
        };

    public void Match(Action on_5M,
        Action on_15M,
        Action on_1H,
        Action on_6H,
        Action on_24H,
        Action on_7D,
        Action<string> otherwise)
    {
        if (this == _5M) on_5M();
        else if (this == _15M) on_15M();
        else if (this == _1H) on_1H();
        else if (this == _6H) on_6H();
        else if (this == _24H) on_24H();
        else if (this == _7D) on_7D();
        else otherwise(Value);
    }
}
