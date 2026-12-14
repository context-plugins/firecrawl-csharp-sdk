using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeMarkdown>))]
public sealed class TypeMarkdown : OpenStringEnum<TypeMarkdown>
{
    private TypeMarkdown(string value) : base(value)
    {
    }

    public static readonly TypeMarkdown Markdown = new("markdown");

    public TResult Match<TResult>(Func<TResult> onMarkdown, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Markdown => onMarkdown(),
            _ => otherwise(Value)
        };

    public void Match(Action onMarkdown, Action<string> otherwise)
    {
        if (this == Markdown) onMarkdown();
        else otherwise(Value);
    }
}
