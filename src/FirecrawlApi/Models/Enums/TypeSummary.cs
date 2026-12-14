using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeSummary>))]
public sealed class TypeSummary : OpenStringEnum<TypeSummary>
{
    private TypeSummary(string value) : base(value)
    {
    }

    public static readonly TypeSummary Summary = new("summary");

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
