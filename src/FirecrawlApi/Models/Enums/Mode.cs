using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed record Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode GitDiff = new("git-diff");

    public static readonly Mode Json = new("json");

    public TResult Match<TResult>(Func<TResult> onGitDiff, Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GitDiff => onGitDiff(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onGitDiff, Action onJson, Action<string> otherwise)
    {
        if (this == GitDiff) onGitDiff();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
