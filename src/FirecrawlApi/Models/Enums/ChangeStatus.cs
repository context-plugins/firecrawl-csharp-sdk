using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The result of the comparison between the two page versions. 'new' means this page did not exist before, 'same' means content has not changed, 'changed' means content has changed, 'removed' means the page was removed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeStatus>))]
public sealed record ChangeStatus : OpenStringEnum<ChangeStatus>
{
    private ChangeStatus(string value) : base(value)
    {
    }

    public static readonly ChangeStatus New = new("new");

    public static readonly ChangeStatus Same = new("same");

    public static readonly ChangeStatus Changed = new("changed");

    public static readonly ChangeStatus Removed = new("removed");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onSame,
        Func<TResult> onChanged,
        Func<TResult> onRemoved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Same => onSame(),
            _ when this == Changed => onChanged(),
            _ when this == Removed => onRemoved(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onSame, Action onChanged, Action onRemoved, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Same) onSame();
        else if (this == Changed) onChanged();
        else if (this == Removed) onRemoved();
        else otherwise(Value);
    }
}
