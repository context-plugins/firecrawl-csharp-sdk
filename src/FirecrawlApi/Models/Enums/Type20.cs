using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Take a screenshot. The links will be in the response's <c>actions.screenshots</c> array.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type20>))]
public sealed record Type20 : OpenStringEnum<Type20>
{
    private Type20(string value) : base(value)
    {
    }

    public static readonly Type20 Screenshot = new("screenshot");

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
