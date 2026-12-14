using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeHtml>))]
public sealed class TypeHtml : OpenStringEnum<TypeHtml>
{
    private TypeHtml(string value) : base(value)
    {
    }

    public static readonly TypeHtml Html = new("html");

    public TResult Match<TResult>(Func<TResult> onHtml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Html => onHtml(),
            _ => otherwise(Value)
        };

    public void Match(Action onHtml, Action<string> otherwise)
    {
        if (this == Html) onHtml();
        else otherwise(Value);
    }
}
