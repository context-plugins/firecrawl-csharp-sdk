using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeNews>))]
public sealed class TypeNews : OpenStringEnum<TypeNews>
{
    private TypeNews(string value) : base(value)
    {
    }

    public static readonly TypeNews News = new("news");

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
