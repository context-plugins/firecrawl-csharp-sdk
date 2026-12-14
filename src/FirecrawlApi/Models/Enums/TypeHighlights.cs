using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeHighlights>))]
public sealed class TypeHighlights : OpenStringEnum<TypeHighlights>
{
    private TypeHighlights(string value) : base(value)
    {
    }

    public static readonly TypeHighlights Highlights = new("highlights");

    public TResult Match<TResult>(Func<TResult> onHighlights, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Highlights => onHighlights(),
            _ => otherwise(Value)
        };

    public void Match(Action onHighlights, Action<string> otherwise)
    {
        if (this == Highlights) onHighlights();
        else otherwise(Value);
    }
}
