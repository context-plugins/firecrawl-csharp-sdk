using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusMonitor>))]
public sealed class StatusMonitor : OpenStringEnum<StatusMonitor>
{
    private StatusMonitor(string value) : base(value)
    {
    }

    public static readonly StatusMonitor Active = new("active");

    public static readonly StatusMonitor Paused = new("paused");

    public static readonly StatusMonitor Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onPaused,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Paused => onPaused(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPaused, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Paused) onPaused();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
