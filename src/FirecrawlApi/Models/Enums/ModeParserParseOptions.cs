using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// PDF parsing mode. "fast": text-only extraction. "auto": text-first with OCR fallback. "ocr": OCR on every page.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeParserParseOptions>))]
public sealed class ModeParserParseOptions : OpenStringEnum<ModeParserParseOptions>
{
    private ModeParserParseOptions(string value) : base(value)
    {
    }

    public static readonly ModeParserParseOptions Fast = new("fast");

    public static readonly ModeParserParseOptions Auto = new("auto");

    public static readonly ModeParserParseOptions Ocr = new("ocr");

    public TResult Match<TResult>(Func<TResult> onFast,
        Func<TResult> onAuto,
        Func<TResult> onOcr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fast => onFast(),
            _ when this == Auto => onAuto(),
            _ when this == Ocr => onOcr(),
            _ => otherwise(Value)
        };

    public void Match(Action onFast, Action onAuto, Action onOcr, Action<string> otherwise)
    {
        if (this == Fast) onFast();
        else if (this == Auto) onAuto();
        else if (this == Ocr) onOcr();
        else otherwise(Value);
    }
}
