using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Issue>))]
public sealed record Issue : OpenStringEnum<Issue>
{
    private Issue(string value) : base(value)
    {
    }

    public static readonly Issue Ok = new("ok");

    public static readonly Issue Degraded = new("degraded");

    public static readonly Issue Unavailable = new("unavailable");

    public static readonly Issue Skipped = new("skipped");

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
