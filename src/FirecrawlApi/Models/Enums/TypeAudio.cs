using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAudio>))]
public sealed class TypeAudio : OpenStringEnum<TypeAudio>
{
    private TypeAudio(string value) : base(value)
    {
    }

    public static readonly TypeAudio Audio = new("audio");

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
