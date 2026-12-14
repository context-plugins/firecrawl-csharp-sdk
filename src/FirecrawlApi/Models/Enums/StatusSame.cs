using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusSame>))]
public sealed class StatusSame : OpenStringEnum<StatusSame>
{
    private StatusSame(string value) : base(value)
    {
    }

    public static readonly StatusSame Same = new("same");

    public static readonly StatusSame New = new("new");

    public static readonly StatusSame Changed = new("changed");

    public static readonly StatusSame Removed = new("removed");

    public static readonly StatusSame Error = new("error");

    public TResult Match<TResult>(Func<TResult> onSame,
        Func<TResult> onNew,
        Func<TResult> onChanged,
        Func<TResult> onRemoved,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Same => onSame(),
            _ when this == New => onNew(),
            _ when this == Changed => onChanged(),
            _ when this == Removed => onRemoved(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSame,
        Action onNew,
        Action onChanged,
        Action onRemoved,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Same) onSame();
        else if (this == New) onNew();
        else if (this == Changed) onChanged();
        else if (this == Removed) onRemoved();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
