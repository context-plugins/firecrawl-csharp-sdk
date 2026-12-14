using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusQueued>))]
public sealed class StatusQueued : OpenStringEnum<StatusQueued>
{
    private StatusQueued(string value) : base(value)
    {
    }

    public static readonly StatusQueued Queued = new("queued");

    public static readonly StatusQueued Running = new("running");

    public static readonly StatusQueued Completed = new("completed");

    public static readonly StatusQueued Failed = new("failed");

    public static readonly StatusQueued Partial = new("partial");

    public static readonly StatusQueued SkippedOverlap = new("skipped_overlap");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onPartial,
        Func<TResult> onSkippedOverlap,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Partial => onPartial(),
            _ when this == SkippedOverlap => onSkippedOverlap(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onRunning,
        Action onCompleted,
        Action onFailed,
        Action onPartial,
        Action onSkippedOverlap,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Partial) onPartial();
        else if (this == SkippedOverlap) onSkippedOverlap();
        else otherwise(Value);
    }
}
