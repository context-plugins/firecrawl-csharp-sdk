using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(ActionModelConverter))]
public record ActionModel
{
    private readonly Optional<Wait> _waitValue;

    private readonly Optional<Click> _clickValue;

    private readonly Optional<WriteText> _writeTextValue;

    private readonly Optional<PressAKey> _pressAKeyValue;

    private readonly Optional<ExecuteJavaScript> _executeJavaScriptValue;

    private readonly Optional<ScreenshotScrapeOptions> _screenshotScrapeOptionsValue;

    private readonly Optional<Scroll> _scrollValue;

    private readonly Optional<Scrape> _scrapeValue;

    private readonly Optional<GeneratePdf> _generatePdfValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ActionModel(Optional<Wait> waitValue,
        Optional<Click> clickValue,
        Optional<WriteText> writeTextValue,
        Optional<PressAKey> pressAKeyValue,
        Optional<ExecuteJavaScript> executeJavaScriptValue,
        Optional<ScreenshotScrapeOptions> screenshotScrapeOptionsValue,
        Optional<Scroll> scrollValue,
        Optional<Scrape> scrapeValue,
        Optional<GeneratePdf> generatePdfValue,
        Optional<UnknownArm> unknownValue)
    {
        _waitValue = waitValue;
        _clickValue = clickValue;
        _writeTextValue = writeTextValue;
        _pressAKeyValue = pressAKeyValue;
        _executeJavaScriptValue = executeJavaScriptValue;
        _screenshotScrapeOptionsValue = screenshotScrapeOptionsValue;
        _scrollValue = scrollValue;
        _scrapeValue = scrapeValue;
        _generatePdfValue = generatePdfValue;
        _unknownValue = unknownValue;
    }

    public static ActionModel Wait(Wait value) =>
        new(
            Optional<Wait>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionModel Click(Click value) =>
        new(
            default,
            Optional<Click>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionModel WriteText(WriteText value) =>
        new(
            default,
            default,
            Optional<WriteText>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionModel PressAKey(PressAKey value) =>
        new(
            default,
            default,
            default,
            Optional<PressAKey>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static ActionModel ExecuteJavaScript(ExecuteJavaScript value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ExecuteJavaScript>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static ActionModel ScreenshotScrapeOptions(ScreenshotScrapeOptions value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ScreenshotScrapeOptions>.Some(value),
            default,
            default,
            default,
            default);

    public static ActionModel Scroll(Scroll value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Scroll>.Some(value),
            default,
            default,
            default);

    public static ActionModel Scrape(Scrape value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Scrape>.Some(value),
            default,
            default);

    public static ActionModel GeneratePdf(GeneratePdf value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<GeneratePdf>.Some(value),
            default);

    internal static ActionModel Unknown(JsonElement value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetWait([NotNullWhen(true)] out Wait? value) => _waitValue.TryGetValue(out value);

    public bool TryGetClick([NotNullWhen(true)] out Click? value) => _clickValue.TryGetValue(out value);

    public bool TryGetWriteText([NotNullWhen(true)] out WriteText? value) => _writeTextValue.TryGetValue(out value);

    public bool TryGetPressAKey([NotNullWhen(true)] out PressAKey? value) => _pressAKeyValue.TryGetValue(out value);

    public bool TryGetExecuteJavaScript([NotNullWhen(true)] out ExecuteJavaScript? value) =>
        _executeJavaScriptValue.TryGetValue(out value);

    public bool TryGetScreenshotScrapeOptions([NotNullWhen(true)] out ScreenshotScrapeOptions? value) =>
        _screenshotScrapeOptionsValue.TryGetValue(out value);

    public bool TryGetScroll([NotNullWhen(true)] out Scroll? value) => _scrollValue.TryGetValue(out value);

    public bool TryGetScrape([NotNullWhen(true)] out Scrape? value) => _scrapeValue.TryGetValue(out value);

    public bool TryGetGeneratePdf([NotNullWhen(true)] out GeneratePdf? value) =>
        _generatePdfValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ActionModel(Wait value) => Wait(value);

    public static implicit operator ActionModel(Click value) => Click(value);

    public static implicit operator ActionModel(WriteText value) => WriteText(value);

    public static implicit operator ActionModel(PressAKey value) => PressAKey(value);

    public static implicit operator ActionModel(ExecuteJavaScript value) => ExecuteJavaScript(value);

    public static implicit operator ActionModel(ScreenshotScrapeOptions value) => ScreenshotScrapeOptions(value);

    public static implicit operator ActionModel(Scroll value) => Scroll(value);

    public static implicit operator ActionModel(Scrape value) => Scrape(value);

    public static implicit operator ActionModel(GeneratePdf value) => GeneratePdf(value);

    public TResult Match<TResult>(Func<Wait, TResult> onWait,
        Func<Click, TResult> onClick,
        Func<WriteText, TResult> onWriteText,
        Func<PressAKey, TResult> onPressAKey,
        Func<ExecuteJavaScript, TResult> onExecuteJavaScript,
        Func<ScreenshotScrapeOptions, TResult> onScreenshotScrapeOptions,
        Func<Scroll, TResult> onScroll,
        Func<Scrape, TResult> onScrape,
        Func<GeneratePdf, TResult> onGeneratePdf,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetWait(out var waitValue) => onWait(waitValue),
            _ when TryGetClick(out var clickValue) => onClick(clickValue),
            _ when TryGetWriteText(out var writeTextValue) => onWriteText(writeTextValue),
            _ when TryGetPressAKey(out var pressAKeyValue) => onPressAKey(pressAKeyValue),
            _ when TryGetExecuteJavaScript(out var executeJavaScriptValue) => onExecuteJavaScript(
                executeJavaScriptValue),
            _ when TryGetScreenshotScrapeOptions(out var screenshotScrapeOptionsValue) => onScreenshotScrapeOptions(
                screenshotScrapeOptionsValue),
            _ when TryGetScroll(out var scrollValue) => onScroll(scrollValue),
            _ when TryGetScrape(out var scrapeValue) => onScrape(scrapeValue),
            _ when TryGetGeneratePdf(out var generatePdfValue) => onGeneratePdf(generatePdfValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ActionModel)} holds no value.")
        };

    public void Match(Action<Wait> onWait,
        Action<Click> onClick,
        Action<WriteText> onWriteText,
        Action<PressAKey> onPressAKey,
        Action<ExecuteJavaScript> onExecuteJavaScript,
        Action<ScreenshotScrapeOptions> onScreenshotScrapeOptions,
        Action<Scroll> onScroll,
        Action<Scrape> onScrape,
        Action<GeneratePdf> onGeneratePdf,
        Action<JsonElement> otherwise)
    {
        if (TryGetWait(out var waitValue)) onWait(waitValue);
        else if (TryGetClick(out var clickValue)) onClick(clickValue);
        else if (TryGetWriteText(out var writeTextValue)) onWriteText(writeTextValue);
        else if (TryGetPressAKey(out var pressAKeyValue)) onPressAKey(pressAKeyValue);
        else if (TryGetExecuteJavaScript(out var executeJavaScriptValue)) onExecuteJavaScript(executeJavaScriptValue);
        else if (TryGetScreenshotScrapeOptions(out var screenshotScrapeOptionsValue)) onScreenshotScrapeOptions(
            screenshotScrapeOptionsValue);
        else if (TryGetScroll(out var scrollValue)) onScroll(scrollValue);
        else if (TryGetScrape(out var scrapeValue)) onScrape(scrapeValue);
        else if (TryGetGeneratePdf(out var generatePdfValue)) onGeneratePdf(generatePdfValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ActionModel)} holds no value.");
    }

    public virtual bool Equals(ActionModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetWait(out var value) => other.TryGetWait(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetClick(out var value) => other.TryGetClick(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWriteText(out var value) => other.TryGetWriteText(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetPressAKey(out var value) => other.TryGetPressAKey(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExecuteJavaScript(out var value) => other.TryGetExecuteJavaScript(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetScreenshotScrapeOptions(out var value) => other.TryGetScreenshotScrapeOptions(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetScroll(out var value) => other.TryGetScroll(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetScrape(out var value) => other.TryGetScrape(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGeneratePdf(out var value) => other.TryGetGeneratePdf(out var otherValue)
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

        if (TryGetWait(out var waitValue))
        {
            hash.Add(0);
            hash.AddValue(waitValue);
        }
        else if (TryGetClick(out var clickValue))
        {
            hash.Add(1);
            hash.AddValue(clickValue);
        }
        else if (TryGetWriteText(out var writeTextValue))
        {
            hash.Add(2);
            hash.AddValue(writeTextValue);
        }
        else if (TryGetPressAKey(out var pressAKeyValue))
        {
            hash.Add(3);
            hash.AddValue(pressAKeyValue);
        }
        else if (TryGetExecuteJavaScript(out var executeJavaScriptValue))
        {
            hash.Add(4);
            hash.AddValue(executeJavaScriptValue);
        }
        else if (TryGetScreenshotScrapeOptions(out var screenshotScrapeOptionsValue))
        {
            hash.Add(5);
            hash.AddValue(screenshotScrapeOptionsValue);
        }
        else if (TryGetScroll(out var scrollValue))
        {
            hash.Add(6);
            hash.AddValue(scrollValue);
        }
        else if (TryGetScrape(out var scrapeValue))
        {
            hash.Add(7);
            hash.AddValue(scrapeValue);
        }
        else if (TryGetGeneratePdf(out var generatePdfValue))
        {
            hash.Add(8);
            hash.AddValue(generatePdfValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(9);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ActionModelConverter : JsonConverter<ActionModel>
{
    public override ActionModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Wait>(root, options, out var waitValue))
        {
            return ActionModel.Wait(waitValue);
        }
        if (JsonSerializer.TryDeserialize<Click>(root, options, out var clickValue))
        {
            return ActionModel.Click(clickValue);
        }
        if (JsonSerializer.TryDeserialize<WriteText>(root, options, out var writeTextValue))
        {
            return ActionModel.WriteText(writeTextValue);
        }
        if (JsonSerializer.TryDeserialize<PressAKey>(root, options, out var pressAKeyValue))
        {
            return ActionModel.PressAKey(pressAKeyValue);
        }
        if (JsonSerializer.TryDeserialize<ExecuteJavaScript>(root, options, out var executeJavaScriptValue))
        {
            return ActionModel.ExecuteJavaScript(executeJavaScriptValue);
        }
        if (JsonSerializer.TryDeserialize<ScreenshotScrapeOptions>(root, options, out var screenshotScrapeOptionsValue))
        {
            return ActionModel.ScreenshotScrapeOptions(screenshotScrapeOptionsValue);
        }
        if (JsonSerializer.TryDeserialize<Scroll>(root, options, out var scrollValue))
        {
            return ActionModel.Scroll(scrollValue);
        }
        if (JsonSerializer.TryDeserialize<Scrape>(root, options, out var scrapeValue))
        {
            return ActionModel.Scrape(scrapeValue);
        }
        if (JsonSerializer.TryDeserialize<GeneratePdf>(root, options, out var generatePdfValue))
        {
            return ActionModel.GeneratePdf(generatePdfValue);
        }
        return ActionModel.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ActionModel value, JsonSerializerOptions options)
    {
        if (value.TryGetWait(out var waitValue))
        {
            JsonSerializer.Serialize(writer, waitValue, options);
        }
        else if (value.TryGetClick(out var clickValue))
        {
            JsonSerializer.Serialize(writer, clickValue, options);
        }
        else if (value.TryGetWriteText(out var writeTextValue))
        {
            JsonSerializer.Serialize(writer, writeTextValue, options);
        }
        else if (value.TryGetPressAKey(out var pressAKeyValue))
        {
            JsonSerializer.Serialize(writer, pressAKeyValue, options);
        }
        else if (value.TryGetExecuteJavaScript(out var executeJavaScriptValue))
        {
            JsonSerializer.Serialize(writer, executeJavaScriptValue, options);
        }
        else if (value.TryGetScreenshotScrapeOptions(out var screenshotScrapeOptionsValue))
        {
            JsonSerializer.Serialize(writer, screenshotScrapeOptionsValue, options);
        }
        else if (value.TryGetScroll(out var scrollValue))
        {
            JsonSerializer.Serialize(writer, scrollValue, options);
        }
        else if (value.TryGetScrape(out var scrapeValue))
        {
            JsonSerializer.Serialize(writer, scrapeValue, options);
        }
        else if (value.TryGetGeneratePdf(out var generatePdfValue))
        {
            JsonSerializer.Serialize(writer, generatePdfValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ActionModel)} contains no valid value to serialize.");
        }
    }
}
