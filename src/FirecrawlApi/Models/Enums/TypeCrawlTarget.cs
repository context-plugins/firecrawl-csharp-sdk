using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeCrawlTarget>))]
public sealed class TypeCrawlTarget : OpenStringEnum<TypeCrawlTarget>
{
    private TypeCrawlTarget(string value) : base(value)
    {
    }

    public static readonly TypeCrawlTarget Crawl = new("crawl");

    public TResult Match<TResult>(Func<TResult> onCrawl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Crawl => onCrawl(),
            _ => otherwise(Value)
        };

    public void Match(Action onCrawl, Action<string> otherwise)
    {
        if (this == Crawl) onCrawl();
        else otherwise(Value);
    }
}
