using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// URL scanning mode for this request. <c>normal</c> checks URLs against Google Web Risk (+2 credits per URL scanned).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeThreatProtectionOverride>))]
public sealed class ModeThreatProtectionOverride : OpenStringEnum<ModeThreatProtectionOverride>
{
    private ModeThreatProtectionOverride(string value) : base(value)
    {
    }

    public static readonly ModeThreatProtectionOverride Off = new("off");

    public static readonly ModeThreatProtectionOverride Normal = new("normal");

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
