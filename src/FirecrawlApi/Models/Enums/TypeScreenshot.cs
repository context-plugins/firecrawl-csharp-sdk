using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeScreenshot>))]
public sealed class TypeScreenshot : OpenStringEnum<TypeScreenshot>
{
    private TypeScreenshot(string value) : base(value)
    {
    }

    public static readonly TypeScreenshot Screenshot = new("screenshot");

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
