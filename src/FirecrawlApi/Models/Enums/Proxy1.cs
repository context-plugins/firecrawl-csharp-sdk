using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Proxy mode for parse uploads. <c>/parse</c> supports only <c>basic</c> and <c>auto</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Proxy1>))]
public sealed record Proxy1 : OpenStringEnum<Proxy1>
{
    private Proxy1(string value) : base(value)
    {
    }

    public static readonly Proxy1 Basic = new("basic");

    public static readonly Proxy1 Auto = new("auto");

    public TResult Match<TResult>(Func<TResult> onBasic, Func<TResult> onAuto, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onAuto, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
