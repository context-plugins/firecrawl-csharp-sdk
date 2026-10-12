using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type3>))]
public sealed record Type3 : OpenStringEnum<Type3>
{
    private Type3(string value) : base(value)
    {
    }

    public static readonly Type3 Html = new("html");

    public TResult Match<TResult>(Func<TResult> onHtml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Html => onHtml(),
            _ => otherwise(Value)
        };

    public void Match(Action onHtml, Action<string> otherwise)
    {
        if (this == Html) onHtml();
        else otherwise(Value);
    }
}
