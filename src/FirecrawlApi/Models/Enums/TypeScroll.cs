using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Scroll the page or a specific element
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeScroll>))]
public sealed class TypeScroll : OpenStringEnum<TypeScroll>
{
    private TypeScroll(string value) : base(value)
    {
    }

    public static readonly TypeScroll Scroll = new("scroll");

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
