using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type10>))]
public sealed record Type10 : OpenStringEnum<Type10>
{
    private Type10(string value) : base(value)
    {
    }

    public static readonly Type10 Branding = new("branding");

    public TResult Match<TResult>(Func<TResult> onBranding, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Branding => onBranding(),
            _ => otherwise(Value)
        };

    public void Match(Action onBranding, Action<string> otherwise)
    {
        if (this == Branding) onBranding();
        else otherwise(Value);
    }
}
