using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type11>))]
public sealed record Type11 : OpenStringEnum<Type11>
{
    private Type11(string value) : base(value)
    {
    }

    public static readonly Type11 Product = new("product");

    public TResult Match<TResult>(Func<TResult> onProduct, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Product => onProduct(),
            _ => otherwise(Value)
        };

    public void Match(Action onProduct, Action<string> otherwise)
    {
        if (this == Product) onProduct();
        else otherwise(Value);
    }
}
