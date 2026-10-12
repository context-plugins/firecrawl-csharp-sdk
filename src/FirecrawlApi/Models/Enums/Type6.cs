using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type6>))]
public sealed record Type6 : OpenStringEnum<Type6>
{
    private Type6(string value) : base(value)
    {
    }

    public static readonly Type6 Images = new("images");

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
