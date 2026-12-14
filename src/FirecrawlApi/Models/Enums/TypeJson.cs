using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeJson>))]
public sealed class TypeJson : OpenStringEnum<TypeJson>
{
    private TypeJson(string value) : base(value)
    {
    }

    public static readonly TypeJson Json = new("json");

    public TResult Match<TResult>(Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else otherwise(Value);
    }
}
