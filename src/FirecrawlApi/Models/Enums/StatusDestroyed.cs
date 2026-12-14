using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusDestroyed>))]
public sealed class StatusDestroyed : OpenStringEnum<StatusDestroyed>
{
    private StatusDestroyed(string value) : base(value)
    {
    }

    public static readonly StatusDestroyed Active = new("active");

    public static readonly StatusDestroyed Destroyed = new("destroyed");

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
