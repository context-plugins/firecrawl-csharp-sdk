using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type15>))]
public sealed record Type15 : OpenStringEnum<Type15>
{
    private Type15(string value) : base(value)
    {
    }

    public static readonly Type15 Question = new("question");

    public TResult Match<TResult>(Func<TResult> onQuestion, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Question => onQuestion(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuestion, Action<string> otherwise)
    {
        if (this == Question) onQuestion();
        else otherwise(Value);
    }
}
