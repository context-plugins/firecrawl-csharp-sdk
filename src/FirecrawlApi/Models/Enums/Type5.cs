using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type5>))]
public sealed record Type5 : OpenStringEnum<Type5>
{
    private Type5(string value) : base(value)
    {
    }

    public static readonly Type5 Links = new("links");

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
