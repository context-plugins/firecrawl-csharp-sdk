using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type13>))]
public sealed record Type13 : OpenStringEnum<Type13>
{
    private Type13(string value) : base(value)
    {
    }

    public static readonly Type13 Audio = new("audio");

    public TResult Match<TResult>(Func<TResult> onAudio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Audio => onAudio(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudio, Action<string> otherwise)
    {
        if (this == Audio) onAudio();
        else otherwise(Value);
    }
}
