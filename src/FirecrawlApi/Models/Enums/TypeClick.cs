using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Click on an element
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeClick>))]
public sealed class TypeClick : OpenStringEnum<TypeClick>
{
    private TypeClick(string value) : base(value)
    {
    }

    public static readonly TypeClick Click = new("click");

    public TResult Match<TResult>(Func<TResult> onClick, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Click => onClick(),
            _ => otherwise(Value)
        };

    public void Match(Action onClick, Action<string> otherwise)
    {
        if (this == Click) onClick();
        else otherwise(Value);
    }
}
