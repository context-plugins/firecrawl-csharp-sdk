using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type14>))]
public sealed record Type14 : OpenStringEnum<Type14>
{
    private Type14(string value) : base(value)
    {
    }

    public static readonly Type14 Video = new("video");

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
