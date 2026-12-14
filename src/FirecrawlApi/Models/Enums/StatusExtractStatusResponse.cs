using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The current status of the extract job
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusExtractStatusResponse>))]
public sealed class StatusExtractStatusResponse : OpenStringEnum<StatusExtractStatusResponse>
{
    private StatusExtractStatusResponse(string value) : base(value)
    {
    }

    public static readonly StatusExtractStatusResponse Completed = new("completed");

    public static readonly StatusExtractStatusResponse Processing = new("processing");

    public static readonly StatusExtractStatusResponse Failed = new("failed");

    public static readonly StatusExtractStatusResponse Cancelled = new("cancelled");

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
