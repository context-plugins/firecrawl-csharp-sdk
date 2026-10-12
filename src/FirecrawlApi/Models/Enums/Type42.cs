using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type42>))]
public sealed record Type42 : OpenStringEnum<Type42>
{
    private Type42(string value) : base(value)
    {
    }

    public static readonly Type42 News = new("news");

    public TResult Match<TResult>(Func<TResult> onNews, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == News => onNews(),
            _ => otherwise(Value)
        };

    public void Match(Action onNews, Action<string> otherwise)
    {
        if (this == News) onNews();
        else otherwise(Value);
    }
}
