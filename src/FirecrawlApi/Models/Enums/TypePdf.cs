using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypePdf>))]
public sealed class TypePdf : OpenStringEnum<TypePdf>
{
    private TypePdf(string value) : base(value)
    {
    }

    public static readonly TypePdf Pdf = new("pdf");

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
