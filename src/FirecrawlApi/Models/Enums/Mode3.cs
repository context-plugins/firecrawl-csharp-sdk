using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// URL scanning mode for this request. <c>normal</c> checks URLs against Google Web Risk (+2 credits per URL scanned).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode3>))]
public sealed record Mode3 : OpenStringEnum<Mode3>
{
    private Mode3(string value) : base(value)
    {
    }

    public static readonly Mode3 Off = new("off");

    public static readonly Mode3 Normal = new("normal");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onNormal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Normal => onNormal(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onNormal, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Normal) onNormal();
        else otherwise(Value);
    }
}
