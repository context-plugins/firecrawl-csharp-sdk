using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(ParseFormatConverter))]
public record ParseFormat
{
    private readonly Optional<Markdown> _markdownValue;

    private readonly Optional<Summary> _summaryValue;

    private readonly Optional<Html> _htmlValue;

    private readonly Optional<RawHtml> _rawHtmlValue;

    private readonly Optional<Links> _linksValue;

    private readonly Optional<Images> _imagesValue;

    private readonly Optional<Json> _jsonValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ParseFormat(Optional<Markdown> markdownValue,
        Optional<Summary> summaryValue,
        Optional<Html> htmlValue,
        Optional<RawHtml> rawHtmlValue,
        Optional<Links> linksValue,
        Optional<Images> imagesValue,
        Optional<Json> jsonValue,
        Optional<UnknownArm> unknownValue)
    {
        _markdownValue = markdownValue;
        _summaryValue = summaryValue;
        _htmlValue = htmlValue;
        _rawHtmlValue = rawHtmlValue;
        _linksValue = linksValue;
        _imagesValue = imagesValue;
        _jsonValue = jsonValue;
        _unknownValue = unknownValue;
    }

    public static ParseFormat Markdown(Markdown value) =>
        new(Optional<Markdown>.Some(value), default, default, default, default, default, default, default);

    public static ParseFormat Summary(Summary value) =>
        new(default, Optional<Summary>.Some(value), default, default, default, default, default, default);

    public static ParseFormat Html(Html value) =>
        new(default, default, Optional<Html>.Some(value), default, default, default, default, default);

    public static ParseFormat RawHtml(RawHtml value) =>
        new(default, default, default, Optional<RawHtml>.Some(value), default, default, default, default);

    public static ParseFormat Links(Links value) =>
        new(default, default, default, default, Optional<Links>.Some(value), default, default, default);

    public static ParseFormat Images(Images value) =>
        new(default, default, default, default, default, Optional<Images>.Some(value), default, default);

    public static ParseFormat Json(Json value) =>
        new(default, default, default, default, default, default, Optional<Json>.Some(value), default);

    internal static ParseFormat Unknown(JsonElement value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetMarkdown([NotNullWhen(true)] out Markdown? value) => _markdownValue.TryGetValue(out value);

    public bool TryGetSummary([NotNullWhen(true)] out Summary? value) => _summaryValue.TryGetValue(out value);

    public bool TryGetHtml([NotNullWhen(true)] out Html? value) => _htmlValue.TryGetValue(out value);

    public bool TryGetRawHtml([NotNullWhen(true)] out RawHtml? value) => _rawHtmlValue.TryGetValue(out value);

    public bool TryGetLinks([NotNullWhen(true)] out Links? value) => _linksValue.TryGetValue(out value);

    public bool TryGetImages([NotNullWhen(true)] out Images? value) => _imagesValue.TryGetValue(out value);

    public bool TryGetJson([NotNullWhen(true)] out Json? value) => _jsonValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ParseFormat(Markdown value) => Markdown(value);

    public static implicit operator ParseFormat(Summary value) => Summary(value);

    public static implicit operator ParseFormat(Html value) => Html(value);

    public static implicit operator ParseFormat(RawHtml value) => RawHtml(value);

    public static implicit operator ParseFormat(Links value) => Links(value);

    public static implicit operator ParseFormat(Images value) => Images(value);

    public static implicit operator ParseFormat(Json value) => Json(value);

    public TResult Match<TResult>(Func<Markdown, TResult> onMarkdown,
        Func<Summary, TResult> onSummary,
        Func<Html, TResult> onHtml,
        Func<RawHtml, TResult> onRawHtml,
        Func<Links, TResult> onLinks,
        Func<Images, TResult> onImages,
        Func<Json, TResult> onJson,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMarkdown(out var markdownValue) => onMarkdown(markdownValue),
            _ when TryGetSummary(out var summaryValue) => onSummary(summaryValue),
            _ when TryGetHtml(out var htmlValue) => onHtml(htmlValue),
            _ when TryGetRawHtml(out var rawHtmlValue) => onRawHtml(rawHtmlValue),
            _ when TryGetLinks(out var linksValue) => onLinks(linksValue),
            _ when TryGetImages(out var imagesValue) => onImages(imagesValue),
            _ when TryGetJson(out var jsonValue) => onJson(jsonValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ParseFormat)} holds no value.")
        };

    public void Match(Action<Markdown> onMarkdown,
        Action<Summary> onSummary,
        Action<Html> onHtml,
        Action<RawHtml> onRawHtml,
        Action<Links> onLinks,
        Action<Images> onImages,
        Action<Json> onJson,
        Action<JsonElement> otherwise)
    {
        if (TryGetMarkdown(out var markdownValue)) onMarkdown(markdownValue);
        else if (TryGetSummary(out var summaryValue)) onSummary(summaryValue);
        else if (TryGetHtml(out var htmlValue)) onHtml(htmlValue);
        else if (TryGetRawHtml(out var rawHtmlValue)) onRawHtml(rawHtmlValue);
        else if (TryGetLinks(out var linksValue)) onLinks(linksValue);
        else if (TryGetImages(out var imagesValue)) onImages(imagesValue);
        else if (TryGetJson(out var jsonValue)) onJson(jsonValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ParseFormat)} holds no value.");
    }

    public virtual bool Equals(ParseFormat? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetMarkdown(out var value) => other.TryGetMarkdown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSummary(out var value) => other.TryGetSummary(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHtml(out var value) => other.TryGetHtml(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRawHtml(out var value) => other.TryGetRawHtml(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLinks(out var value) => other.TryGetLinks(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetImages(out var value) => other.TryGetImages(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJson(out var value) => other.TryGetJson(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetMarkdown(out var markdownValue))
        {
            hash.Add(0);
            hash.AddValue(markdownValue);
        }
        else if (TryGetSummary(out var summaryValue))
        {
            hash.Add(1);
            hash.AddValue(summaryValue);
        }
        else if (TryGetHtml(out var htmlValue))
        {
            hash.Add(2);
            hash.AddValue(htmlValue);
        }
        else if (TryGetRawHtml(out var rawHtmlValue))
        {
            hash.Add(3);
            hash.AddValue(rawHtmlValue);
        }
        else if (TryGetLinks(out var linksValue))
        {
            hash.Add(4);
            hash.AddValue(linksValue);
        }
        else if (TryGetImages(out var imagesValue))
        {
            hash.Add(5);
            hash.AddValue(imagesValue);
        }
        else if (TryGetJson(out var jsonValue))
        {
            hash.Add(6);
            hash.AddValue(jsonValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(7);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ParseFormatConverter : JsonConverter<ParseFormat>
{
    public override ParseFormat Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Markdown>(root, options, out var markdownValue))
        {
            return ParseFormat.Markdown(markdownValue);
        }
        if (JsonSerializer.TryDeserialize<Summary>(root, options, out var summaryValue))
        {
            return ParseFormat.Summary(summaryValue);
        }
        if (JsonSerializer.TryDeserialize<Html>(root, options, out var htmlValue))
        {
            return ParseFormat.Html(htmlValue);
        }
        if (JsonSerializer.TryDeserialize<RawHtml>(root, options, out var rawHtmlValue))
        {
            return ParseFormat.RawHtml(rawHtmlValue);
        }
        if (JsonSerializer.TryDeserialize<Links>(root, options, out var linksValue))
        {
            return ParseFormat.Links(linksValue);
        }
        if (JsonSerializer.TryDeserialize<Images>(root, options, out var imagesValue))
        {
            return ParseFormat.Images(imagesValue);
        }
        if (JsonSerializer.TryDeserialize<Json>(root, options, out var jsonValue))
        {
            return ParseFormat.Json(jsonValue);
        }
        return ParseFormat.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ParseFormat value, JsonSerializerOptions options)
    {
        if (value.TryGetMarkdown(out var markdownValue))
        {
            JsonSerializer.Serialize(writer, markdownValue, options);
        }
        else if (value.TryGetSummary(out var summaryValue))
        {
            JsonSerializer.Serialize(writer, summaryValue, options);
        }
        else if (value.TryGetHtml(out var htmlValue))
        {
            JsonSerializer.Serialize(writer, htmlValue, options);
        }
        else if (value.TryGetRawHtml(out var rawHtmlValue))
        {
            JsonSerializer.Serialize(writer, rawHtmlValue, options);
        }
        else if (value.TryGetLinks(out var linksValue))
        {
            JsonSerializer.Serialize(writer, linksValue, options);
        }
        else if (value.TryGetImages(out var imagesValue))
        {
            JsonSerializer.Serialize(writer, imagesValue, options);
        }
        else if (value.TryGetJson(out var jsonValue))
        {
            JsonSerializer.Serialize(writer, jsonValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ParseFormat)} contains no valid value to serialize.");
        }
    }
}
