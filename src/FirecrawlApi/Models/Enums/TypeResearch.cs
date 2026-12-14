using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeResearch>))]
public sealed class TypeResearch : OpenStringEnum<TypeResearch>
{
    private TypeResearch(string value) : base(value)
    {
    }

    public static readonly TypeResearch Research = new("research");

    public TResult Match<TResult>(Func<TResult> onResearch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Research => onResearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onResearch, Action<string> otherwise)
    {
        if (this == Research) onResearch();
        else otherwise(Value);
    }
}
