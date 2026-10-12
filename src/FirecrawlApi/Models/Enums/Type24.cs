using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Scroll the page or a specific element
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type24>))]
public sealed record Type24 : OpenStringEnum<Type24>
{
    private Type24(string value) : base(value)
    {
    }

    public static readonly Type24 Scroll = new("scroll");

    public TResult Match<TResult>(Func<TResult> onScroll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scroll => onScroll(),
            _ => otherwise(Value)
        };

    public void Match(Action onScroll, Action<string> otherwise)
    {
        if (this == Scroll) onScroll();
        else otherwise(Value);
    }
}
