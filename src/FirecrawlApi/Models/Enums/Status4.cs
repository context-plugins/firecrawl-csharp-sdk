using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The current status of the extract job
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status4>))]
public sealed record Status4 : OpenStringEnum<Status4>
{
    private Status4(string value) : base(value)
    {
    }

    public static readonly Status4 Completed = new("completed");

    public static readonly Status4 Processing = new("processing");

    public static readonly Status4 Failed = new("failed");

    public static readonly Status4 Cancelled = new("cancelled");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onProcessing,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Processing => onProcessing(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted,
        Action onProcessing,
        Action onFailed,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Processing) onProcessing();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
