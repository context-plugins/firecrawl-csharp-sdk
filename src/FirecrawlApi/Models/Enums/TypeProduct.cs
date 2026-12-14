using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeProduct>))]
public sealed class TypeProduct : OpenStringEnum<TypeProduct>
{
    private TypeProduct(string value) : base(value)
    {
    }

    public static readonly TypeProduct Product = new("product");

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
