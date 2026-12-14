using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Press a key on the page
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePressAKey>))]
public sealed class TypePressAKey : OpenStringEnum<TypePressAKey>
{
    private TypePressAKey(string value) : base(value)
    {
    }

    public static readonly TypePressAKey Press = new("press");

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
