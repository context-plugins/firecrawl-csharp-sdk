using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Write text into an input field, text area, or contenteditable element. Note: You must first focus the element using a 'click' action before writing. The text will be typed character by character to simulate keyboard input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type22>))]
public sealed record Type22 : OpenStringEnum<Type22>
{
    private Type22(string value) : base(value)
    {
    }

    public static readonly Type22 Write = new("write");

    public TResult Match<TResult>(Func<TResult> onWrite, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Write => onWrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onWrite, Action<string> otherwise)
    {
        if (this == Write) onWrite();
        else otherwise(Value);
    }
}
