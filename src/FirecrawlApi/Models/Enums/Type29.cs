using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type29>))]
public sealed record Type29 : OpenStringEnum<Type29>
{
    private Type29(string value) : base(value)
    {
    }

    public static readonly Type29 Search = new("search");

    public TResult Match<TResult>(Func<TResult> onSearch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Search => onSearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onSearch, Action<string> otherwise)
    {
        if (this == Search) onSearch();
        else otherwise(Value);
    }
}
