using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type16>))]
public sealed record Type16 : OpenStringEnum<Type16>
{
    private Type16(string value) : base(value)
    {
    }

    public static readonly Type16 Highlights = new("highlights");

    public TResult Match<TResult>(Func<TResult> onHighlights, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Highlights => onHighlights(),
            _ => otherwise(Value)
        };

    public void Match(Action onHighlights, Action<string> otherwise)
    {
        if (this == Highlights) onHighlights();
        else otherwise(Value);
    }
}
