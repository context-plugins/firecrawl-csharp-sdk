using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Skills>))]
public sealed record Skills : OpenStringEnum<Skills>
{
    private Skills(string value) : base(value)
    {
    }

    public static readonly Skills Only = new("only");

    public TResult Match<TResult>(Func<TResult> onOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Only => onOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnly, Action<string> otherwise)
    {
        if (this == Only) onOnly();
        else otherwise(Value);
    }
}
