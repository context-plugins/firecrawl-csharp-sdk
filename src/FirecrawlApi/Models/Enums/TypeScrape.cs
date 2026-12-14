using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Scrape the current page content, returns the url and the html.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeScrape>))]
public sealed class TypeScrape : OpenStringEnum<TypeScrape>
{
    private TypeScrape(string value) : base(value)
    {
    }

    public static readonly TypeScrape Scrape = new("scrape");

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
