using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type43>))]
public sealed record Type43 : OpenStringEnum<Type43>
{
    private Type43(string value) : base(value)
    {
    }

    public static readonly Type43 Github = new("github");

    public TResult Match<TResult>(Func<TResult> onGithub, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Github => onGithub(),
            _ => otherwise(Value)
        };

    public void Match(Action onGithub, Action<string> otherwise)
    {
        if (this == Github) onGithub();
        else otherwise(Value);
    }
}
