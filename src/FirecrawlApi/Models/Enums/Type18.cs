using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Wait for a specified amount of milliseconds
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type18>))]
public sealed record Type18 : OpenStringEnum<Type18>
{
    private Type18(string value) : base(value)
    {
    }

    public static readonly Type18 Wait = new("wait");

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
