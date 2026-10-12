using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// What to do when the classifier can't be reached: <c>closed</c> blocks the request, <c>open</c> allows it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailurePolicy>))]
public sealed record FailurePolicy : OpenStringEnum<FailurePolicy>
{
    private FailurePolicy(string value) : base(value)
    {
    }

    public static readonly FailurePolicy Open = new("open");

    public static readonly FailurePolicy Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onClosed, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
