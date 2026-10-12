using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Press a key on the page
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type23>))]
public sealed record Type23 : OpenStringEnum<Type23>
{
    private Type23(string value) : base(value)
    {
    }

    public static readonly Type23 Press = new("press");

    public TResult Match<TResult>(Func<TResult> onPress, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Press => onPress(),
            _ => otherwise(Value)
        };

    public void Match(Action onPress, Action<string> otherwise)
    {
        if (this == Press) onPress();
        else otherwise(Value);
    }
}
