using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Take a screenshot. The links will be in the response's <c>actions.screenshots</c> array.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeScreenshotScrapeOptions>))]
public sealed class TypeScreenshotScrapeOptions : OpenStringEnum<TypeScreenshotScrapeOptions>
{
    private TypeScreenshotScrapeOptions(string value) : base(value)
    {
    }

    public static readonly TypeScreenshotScrapeOptions Screenshot = new("screenshot");

    public TResult Match<TResult>(Func<TResult> onScreenshot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Screenshot => onScreenshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onScreenshot, Action<string> otherwise)
    {
        if (this == Screenshot) onScreenshot();
        else otherwise(Value);
    }
}
