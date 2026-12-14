using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Threat protection mode. <c>off</c> disables checks; <c>normal</c> checks URLs against Google Web Risk (+2 credits per URL scanned).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeOff>))]
public sealed class ModeOff : OpenStringEnum<ModeOff>
{
    private ModeOff(string value) : base(value)
    {
    }

    public static readonly ModeOff Off = new("off");

    public static readonly ModeOff Normal = new("normal");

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
