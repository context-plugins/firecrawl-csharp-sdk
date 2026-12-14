using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusCancelled>))]
public sealed class StatusCancelled : OpenStringEnum<StatusCancelled>
{
    private StatusCancelled(string value) : base(value)
    {
    }

    public static readonly StatusCancelled Cancelled = new("cancelled");

    public TResult Match<TResult>(Func<TResult> onCancelled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCancelled, Action<string> otherwise)
    {
        if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
