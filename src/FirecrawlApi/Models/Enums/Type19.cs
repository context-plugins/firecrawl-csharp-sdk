using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Wait for a specific element to appear
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type19>))]
public sealed record Type19 : OpenStringEnum<Type19>
{
    private Type19(string value) : base(value)
    {
    }

    public static readonly Type19 Wait = new("wait");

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
