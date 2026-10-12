using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type4>))]
public sealed record Type4 : OpenStringEnum<Type4>
{
    private Type4(string value) : base(value)
    {
    }

    public static readonly Type4 RawHtml = new("rawHtml");

    public TResult Match<TResult>(Func<TResult> onRawHtml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RawHtml => onRawHtml(),
            _ => otherwise(Value)
        };

    public void Match(Action onRawHtml, Action<string> otherwise)
    {
        if (this == RawHtml) onRawHtml();
        else otherwise(Value);
    }
}
