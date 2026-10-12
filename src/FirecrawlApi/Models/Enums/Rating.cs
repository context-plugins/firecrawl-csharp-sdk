using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Rating>))]
public sealed record Rating : OpenStringEnum<Rating>
{
    private Rating(string value) : base(value)
    {
    }

    public static readonly Rating Good = new("good");

    public static readonly Rating Partial = new("partial");

    public static readonly Rating Bad = new("bad");

    public TResult Match<TResult>(Func<TResult> onGood,
        Func<TResult> onPartial,
        Func<TResult> onBad,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Good => onGood(),
            _ when this == Partial => onPartial(),
            _ when this == Bad => onBad(),
            _ => otherwise(Value)
        };

    public void Match(Action onGood, Action onPartial, Action onBad, Action<string> otherwise)
    {
        if (this == Good) onGood();
        else if (this == Partial) onPartial();
        else if (this == Bad) onBad();
        else otherwise(Value);
    }
}
