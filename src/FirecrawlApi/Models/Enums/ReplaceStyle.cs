using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// <c>tag</c> replaces spans with placeholders like <c>&lt;EMAIL&gt;</c>, <c>mask</c> replaces characters with <c>*</c>, and <c>remove</c> deletes the span text.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplaceStyle>))]
public sealed record ReplaceStyle : OpenStringEnum<ReplaceStyle>
{
    private ReplaceStyle(string value) : base(value)
    {
    }

    public static readonly ReplaceStyle Tag = new("tag");

    public static readonly ReplaceStyle Mask = new("mask");

    public static readonly ReplaceStyle Remove = new("remove");

    public TResult Match<TResult>(Func<TResult> onTag,
        Func<TResult> onMask,
        Func<TResult> onRemove,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tag => onTag(),
            _ when this == Mask => onMask(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onTag, Action onMask, Action onRemove, Action<string> otherwise)
    {
        if (this == Tag) onTag();
        else if (this == Mask) onMask();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
