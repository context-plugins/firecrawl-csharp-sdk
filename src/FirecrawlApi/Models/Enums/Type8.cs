using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type8>))]
public sealed record Type8 : OpenStringEnum<Type8>
{
    private Type8(string value) : base(value)
    {
    }

    public static readonly Type8 Json = new("json");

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
