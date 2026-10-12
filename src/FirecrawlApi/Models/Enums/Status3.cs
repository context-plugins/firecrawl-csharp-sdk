using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status3>))]
public sealed record Status3 : OpenStringEnum<Status3>
{
    private Status3(string value) : base(value)
    {
    }

    public static readonly Status3 Same = new("same");

    public static readonly Status3 New = new("new");

    public static readonly Status3 Changed = new("changed");

    public static readonly Status3 Removed = new("removed");

    public static readonly Status3 Error = new("error");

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
