using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Endpoint>))]
public sealed record Endpoint : OpenStringEnum<Endpoint>
{
    private Endpoint(string value) : base(value)
    {
    }

    public static readonly Endpoint Search = new("search");

    public static readonly Endpoint Scrape = new("scrape");

    public static readonly Endpoint Parse = new("parse");

    public static readonly Endpoint Map = new("map");

    public TResult Match<TResult>(Func<TResult> onSearch,
        Func<TResult> onScrape,
        Func<TResult> onParse,
        Func<TResult> onMap,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Search => onSearch(),
            _ when this == Scrape => onScrape(),
            _ when this == Parse => onParse(),
            _ when this == Map => onMap(),
            _ => otherwise(Value)
        };

    public void Match(Action onSearch, Action onScrape, Action onParse, Action onMap, Action<string> otherwise)
    {
        if (this == Search) onSearch();
        else if (this == Scrape) onScrape();
        else if (this == Parse) onParse();
        else if (this == Map) onMap();
        else otherwise(Value);
    }
}
