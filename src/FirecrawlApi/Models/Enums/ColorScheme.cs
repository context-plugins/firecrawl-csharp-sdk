using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The detected color scheme of the page.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorScheme>))]
public sealed record ColorScheme : OpenStringEnum<ColorScheme>
{
    private ColorScheme(string value) : base(value)
    {
    }

    public static readonly ColorScheme Light = new("light");

    public static readonly ColorScheme Dark = new("dark");

    public TResult Match<TResult>(Func<TResult> onLight, Func<TResult> onDark, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Light => onLight(),
            _ when this == Dark => onDark(),
            _ => otherwise(Value)
        };

    public void Match(Action onLight, Action onDark, Action<string> otherwise)
    {
        if (this == Light) onLight();
        else if (this == Dark) onDark();
        else otherwise(Value);
    }
}
