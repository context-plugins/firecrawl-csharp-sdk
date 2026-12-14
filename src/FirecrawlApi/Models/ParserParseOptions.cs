using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record ParserParseOptions
{
    [JsonPropertyName("type")]
    public required TypePdf Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// PDF parsing mode. "fast": text-only extraction. "auto": text-first with OCR fallback. "ocr": OCR on every page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public ModeParserParseOptions? Mode { get; init; } = ModeParserParseOptions.Auto;

    /// <summary>
    /// Maximum number of pages to parse from the PDF.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxPages")]
    [Minimum(1)]
    [Maximum(10000)]
    public int? MaxPages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
