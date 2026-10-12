using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type9>))]
public sealed record Type9 : OpenStringEnum<Type9>
{
    private Type9(string value) : base(value)
    {
    }

    public static readonly Type9 ChangeTracking = new("changeTracking");

    public TResult Match<TResult>(Func<TResult> onChangeTracking, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChangeTracking => onChangeTracking(),
            _ => otherwise(Value)
        };

    public void Match(Action onChangeTracking, Action<string> otherwise)
    {
        if (this == ChangeTracking) onChangeTracking();
        else otherwise(Value);
    }
}
