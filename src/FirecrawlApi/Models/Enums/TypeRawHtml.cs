using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeRawHtml>))]
public sealed class TypeRawHtml : OpenStringEnum<TypeRawHtml>
{
    private TypeRawHtml(string value) : base(value)
    {
    }

    public static readonly TypeRawHtml RawHtml = new("rawHtml");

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
