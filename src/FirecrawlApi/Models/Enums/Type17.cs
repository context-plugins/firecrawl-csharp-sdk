using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type17>))]
public sealed record Type17 : OpenStringEnum<Type17>
{
    private Type17(string value) : base(value)
    {
    }

    public static readonly Type17 Pdf = new("pdf");

    public TResult Match<TResult>(Func<TResult> onPdf, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf, Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else otherwise(Value);
    }
}
