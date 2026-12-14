using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeWeb>))]
public sealed class TypeWeb : OpenStringEnum<TypeWeb>
{
    private TypeWeb(string value) : base(value)
    {
    }

    public static readonly TypeWeb Web = new("web");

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
