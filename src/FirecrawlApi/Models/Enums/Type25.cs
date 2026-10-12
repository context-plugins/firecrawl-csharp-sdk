using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Scrape the current page content, returns the url and the html.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type25>))]
public sealed record Type25 : OpenStringEnum<Type25>
{
    private Type25(string value) : base(value)
    {
    }

    public static readonly Type25 Scrape = new("scrape");

    public TResult Match<TResult>(Func<TResult> onScrape, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scrape => onScrape(),
            _ => otherwise(Value)
        };

    public void Match(Action onScrape, Action<string> otherwise)
    {
        if (this == Scrape) onScrape();
        else otherwise(Value);
    }
}
