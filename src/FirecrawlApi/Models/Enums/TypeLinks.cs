using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeLinks>))]
public sealed class TypeLinks : OpenStringEnum<TypeLinks>
{
    private TypeLinks(string value) : base(value)
    {
    }

    public static readonly TypeLinks Links = new("links");

    public TResult Match<TResult>(Func<TResult> onLinks, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Links => onLinks(),
            _ => otherwise(Value)
        };

    public void Match(Action onLinks, Action<string> otherwise)
    {
        if (this == Links) onLinks();
        else otherwise(Value);
    }
}
