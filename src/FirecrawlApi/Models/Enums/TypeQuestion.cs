using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeQuestion>))]
public sealed class TypeQuestion : OpenStringEnum<TypeQuestion>
{
    private TypeQuestion(string value) : base(value)
    {
    }

    public static readonly TypeQuestion Question = new("question");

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
