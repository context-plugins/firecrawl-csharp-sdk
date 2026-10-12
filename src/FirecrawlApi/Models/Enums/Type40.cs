using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type40>))]
public sealed record Type40 : OpenStringEnum<Type40>
{
    private Type40(string value) : base(value)
    {
    }

    public static readonly Type40 Web = new("web");

    public TResult Match<TResult>(Func<TResult> onWeb, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Web => onWeb(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeb, Action<string> otherwise)
    {
        if (this == Web) onWeb();
        else otherwise(Value);
    }
}
