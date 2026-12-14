using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeBranding>))]
public sealed class TypeBranding : OpenStringEnum<TypeBranding>
{
    private TypeBranding(string value) : base(value)
    {
    }

    public static readonly TypeBranding Branding = new("branding");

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
