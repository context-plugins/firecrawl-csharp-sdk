using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Trigger>))]
public sealed record Trigger : OpenStringEnum<Trigger>
{
    private Trigger(string value) : base(value)
    {
    }

    public static readonly Trigger Scheduled = new("scheduled");

    public static readonly Trigger Manual = new("manual");

    public TResult Match<TResult>(Func<TResult> onScheduled, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled, Action onManual, Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
