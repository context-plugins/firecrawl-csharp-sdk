using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Behavior when the classifier is unreachable: <c>closed</c> blocks (default), <c>open</c> allows.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailurePolicy1>))]
public sealed record FailurePolicy1 : OpenStringEnum<FailurePolicy1>
{
    private FailurePolicy1(string value) : base(value)
    {
    }

    public static readonly FailurePolicy1 Open = new("open");

    public static readonly FailurePolicy1 Closed = new("closed");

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
