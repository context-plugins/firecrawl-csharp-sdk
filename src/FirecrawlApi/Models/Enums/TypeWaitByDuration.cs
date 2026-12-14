using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Wait for a specified amount of milliseconds
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeWaitByDuration>))]
public sealed class TypeWaitByDuration : OpenStringEnum<TypeWaitByDuration>
{
    private TypeWaitByDuration(string value) : base(value)
    {
    }

    public static readonly TypeWaitByDuration Wait = new("wait");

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
