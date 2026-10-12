using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status10>))]
public sealed record Status10 : OpenStringEnum<Status10>
{
    private Status10(string value) : base(value)
    {
    }

    public static readonly Status10 Active = new("active");

    public static readonly Status10 Destroyed = new("destroyed");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDestroyed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Destroyed => onDestroyed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDestroyed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Destroyed) onDestroyed();
        else otherwise(Value);
    }
}
