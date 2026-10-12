using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type44>))]
public sealed record Type44 : OpenStringEnum<Type44>
{
    private Type44(string value) : base(value)
    {
    }

    public static readonly Type44 Research = new("research");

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
