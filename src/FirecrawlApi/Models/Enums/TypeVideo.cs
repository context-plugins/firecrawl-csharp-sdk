using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeVideo>))]
public sealed class TypeVideo : OpenStringEnum<TypeVideo>
{
    private TypeVideo(string value) : base(value)
    {
    }

    public static readonly TypeVideo Video = new("video");

    public TResult Match<TResult>(Func<TResult> onVideo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Video => onVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onVideo, Action<string> otherwise)
    {
        if (this == Video) onVideo();
        else otherwise(Value);
    }
}
