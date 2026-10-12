using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Mode5>))]
public sealed record Mode5 : OpenStringEnum<Mode5>
{
    private Mode5(string value) : base(value)
    {
    }

    public static readonly Mode5 Similar = new("similar");

    public static readonly Mode5 Citers = new("citers");

    public static readonly Mode5 References = new("references");

    public TResult Match<TResult>(Func<TResult> onSimilar,
        Func<TResult> onCiters,
        Func<TResult> onReferences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Similar => onSimilar(),
            _ when this == Citers => onCiters(),
            _ when this == References => onReferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onSimilar, Action onCiters, Action onReferences, Action<string> otherwise)
    {
        if (this == Similar) onSimilar();
        else if (this == Citers) onCiters();
        else if (this == References) onReferences();
        else otherwise(Value);
    }
}
