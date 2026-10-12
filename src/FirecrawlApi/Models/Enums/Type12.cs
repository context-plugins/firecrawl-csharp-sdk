using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type12>))]
public sealed record Type12 : OpenStringEnum<Type12>
{
    private Type12(string value) : base(value)
    {
    }

    public static readonly Type12 Menu = new("menu");

    public TResult Match<TResult>(Func<TResult> onMenu, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Menu => onMenu(),
            _ => otherwise(Value)
        };

    public void Match(Action onMenu, Action<string> otherwise)
    {
        if (this == Menu) onMenu();
        else otherwise(Value);
    }
}
