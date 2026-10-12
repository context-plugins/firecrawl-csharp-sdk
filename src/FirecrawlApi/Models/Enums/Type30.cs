using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type30>))]
public sealed record Type30 : OpenStringEnum<Type30>
{
    private Type30(string value) : base(value)
    {
    }

    public static readonly Type30 Added = new("added");

    public static readonly Type30 Removed = new("removed");

    public static readonly Type30 Changed = new("changed");

    public TResult Match<TResult>(Func<TResult> onAdded,
        Func<TResult> onRemoved,
        Func<TResult> onChanged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Added => onAdded(),
            _ when this == Removed => onRemoved(),
            _ when this == Changed => onChanged(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdded, Action onRemoved, Action onChanged, Action<string> otherwise)
    {
        if (this == Added) onAdded();
        else if (this == Removed) onRemoved();
        else if (this == Changed) onChanged();
        else otherwise(Value);
    }
}
