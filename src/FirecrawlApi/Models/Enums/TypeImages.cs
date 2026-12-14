using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeImages>))]
public sealed class TypeImages : OpenStringEnum<TypeImages>
{
    private TypeImages(string value) : base(value)
    {
    }

    public static readonly TypeImages Images = new("images");

    public TResult Match<TResult>(Func<TResult> onImages, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Images => onImages(),
            _ => otherwise(Value)
        };

    public void Match(Action onImages, Action<string> otherwise)
    {
        if (this == Images) onImages();
        else otherwise(Value);
    }
}
