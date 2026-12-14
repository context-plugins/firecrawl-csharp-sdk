using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// PDF parsing mode. "fast": text-based extraction only (embedded text, fastest). "auto" (default): attempts fast extraction first, falls back to OCR if needed. "ocr": forces OCR parsing on every page.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeParser>))]
public sealed class ModeParser : OpenStringEnum<ModeParser>
{
    private ModeParser(string value) : base(value)
    {
    }

    public static readonly ModeParser Fast = new("fast");

    public static readonly ModeParser Auto = new("auto");

    public static readonly ModeParser Ocr = new("ocr");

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
