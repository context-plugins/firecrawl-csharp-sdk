using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Generate a PDF of the current page. The PDF will be returned in the <c>actions.pdfs</c> array of the response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGeneratePdf>))]
public sealed class TypeGeneratePdf : OpenStringEnum<TypeGeneratePdf>
{
    private TypeGeneratePdf(string value) : base(value)
    {
    }

    public static readonly TypeGeneratePdf Pdf = new("pdf");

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
