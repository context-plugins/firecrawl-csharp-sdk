using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type2>))]
public sealed record Type2 : OpenStringEnum<Type2>
{
    private Type2(string value) : base(value)
    {
    }

    public static readonly Type2 Summary = new("summary");

    public TResult Match<TResult>(Func<TResult> onSummary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Summary => onSummary(),
            _ => otherwise(Value)
        };

    public void Match(Action onSummary, Action<string> otherwise)
    {
        if (this == Summary) onSummary();
        else otherwise(Value);
    }
}
