using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Readme>))]
public sealed record Readme : OpenStringEnum<Readme>
{
    private Readme(string value) : base(value)
    {
    }

    public static readonly Readme Ok = new("ok");

    public static readonly Readme Degraded = new("degraded");

    public static readonly Readme Unavailable = new("unavailable");

    public static readonly Readme Skipped = new("skipped");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onDegraded,
        Func<TResult> onUnavailable,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Degraded => onDegraded(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onDegraded, Action onUnavailable, Action onSkipped, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Degraded) onDegraded();
        else if (this == Unavailable) onUnavailable();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
