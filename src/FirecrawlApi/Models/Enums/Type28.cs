using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type28>))]
public sealed record Type28 : OpenStringEnum<Type28>
{
    private Type28(string value) : base(value)
    {
    }

    public static readonly Type28 Crawl = new("crawl");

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
