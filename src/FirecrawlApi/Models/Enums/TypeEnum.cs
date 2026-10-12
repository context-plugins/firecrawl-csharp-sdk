using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Scrape = new("scrape");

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
