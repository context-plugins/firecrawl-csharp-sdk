using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Enterprise>))]
public sealed record Enterprise : OpenStringEnum<Enterprise>
{
    private Enterprise(string value) : base(value)
    {
    }

    public static readonly Enterprise Anon = new("anon");

    public static readonly Enterprise Zdr = new("zdr");

    public TResult Match<TResult>(Func<TResult> onAnon, Func<TResult> onZdr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Anon => onAnon(),
            _ when this == Zdr => onZdr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnon, Action onZdr, Action<string> otherwise)
    {
        if (this == Anon) onAnon();
        else if (this == Zdr) onZdr();
        else otherwise(Value);
    }
}
