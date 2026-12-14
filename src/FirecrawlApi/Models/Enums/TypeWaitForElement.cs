using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Wait for a specific element to appear
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeWaitForElement>))]
public sealed class TypeWaitForElement : OpenStringEnum<TypeWaitForElement>
{
    private TypeWaitForElement(string value) : base(value)
    {
    }

    public static readonly TypeWaitForElement Wait = new("wait");

    public TResult Match<TResult>(Func<TResult> onWait, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Wait => onWait(),
            _ => otherwise(Value)
        };

    public void Match(Action onWait, Action<string> otherwise)
    {
        if (this == Wait) onWait();
        else otherwise(Value);
    }
}
