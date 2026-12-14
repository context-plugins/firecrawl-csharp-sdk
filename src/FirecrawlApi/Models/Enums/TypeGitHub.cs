using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeGitHub>))]
public sealed class TypeGitHub : OpenStringEnum<TypeGitHub>
{
    private TypeGitHub(string value) : base(value)
    {
    }

    public static readonly TypeGitHub Github = new("github");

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
