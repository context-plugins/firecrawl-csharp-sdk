using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Redaction strategy. <c>accurate</c> is model-only and optimized for precision, <c>aggressive</c> increases recall with additional heuristics, and <c>fast</c> uses heuristics without the model call.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeRedactPiiOptions>))]
public sealed class ModeRedactPiiOptions : OpenStringEnum<ModeRedactPiiOptions>
{
    private ModeRedactPiiOptions(string value) : base(value)
    {
    }

    public static readonly ModeRedactPiiOptions Accurate = new("accurate");

    public static readonly ModeRedactPiiOptions Aggressive = new("aggressive");

    public static readonly ModeRedactPiiOptions Fast = new("fast");

    public TResult Match<TResult>(Func<TResult> onAccurate,
        Func<TResult> onAggressive,
        Func<TResult> onFast,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accurate => onAccurate(),
            _ when this == Aggressive => onAggressive(),
            _ when this == Fast => onFast(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccurate, Action onAggressive, Action onFast, Action<string> otherwise)
    {
        if (this == Accurate) onAccurate();
        else if (this == Aggressive) onAggressive();
        else if (this == Fast) onFast();
        else otherwise(Value);
    }
}
