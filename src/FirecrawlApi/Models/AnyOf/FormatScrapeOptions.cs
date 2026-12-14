using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(FormatScrapeOptionsConverter))]
public record FormatScrapeOptions
{
    private readonly Optional<Question> _questionValue;

    private readonly Optional<Highlights> _highlightsValue;

    private readonly Optional<Markdown> _markdownValue;

    private readonly Optional<Summary> _summaryValue;

    private readonly Optional<Html> _htmlValue;

    private readonly Optional<RawHtml> _rawHtmlValue;

    private readonly Optional<Links> _linksValue;

    private readonly Optional<Images> _imagesValue;

    private readonly Optional<Screenshot> _screenshotValue;

    private readonly Optional<Json> _jsonValue;

    private readonly Optional<ChangeTracking> _changeTrackingValue;

    private readonly Optional<Branding> _brandingValue;

    private readonly Optional<Product> _productValue;

    private readonly Optional<Menu> _menuValue;

    private readonly Optional<Audio> _audioValue;

    private readonly Optional<Video> _videoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private FormatScrapeOptions(Optional<Question> questionValue,
        Optional<Highlights> highlightsValue,
        Optional<Markdown> markdownValue,
        Optional<Summary> summaryValue,
        Optional<Html> htmlValue,
        Optional<RawHtml> rawHtmlValue,
        Optional<Links> linksValue,
        Optional<Images> imagesValue,
        Optional<Screenshot> screenshotValue,
        Optional<Json> jsonValue,
        Optional<ChangeTracking> changeTrackingValue,
        Optional<Branding> brandingValue,
        Optional<Product> productValue,
        Optional<Menu> menuValue,
        Optional<Audio> audioValue,
        Optional<Video> videoValue,
        Optional<UnknownArm> unknownValue)
    {
        _questionValue = questionValue;
        _highlightsValue = highlightsValue;
        _markdownValue = markdownValue;
        _summaryValue = summaryValue;
        _htmlValue = htmlValue;
        _rawHtmlValue = rawHtmlValue;
        _linksValue = linksValue;
        _imagesValue = imagesValue;
        _screenshotValue = screenshotValue;
        _jsonValue = jsonValue;
        _changeTrackingValue = changeTrackingValue;
        _brandingValue = brandingValue;
        _productValue = productValue;
        _menuValue = menuValue;
        _audioValue = audioValue;
        _videoValue = videoValue;
        _unknownValue = unknownValue;
    }

    public static FormatScrapeOptions Question(Question value) =>
        new(
            Optional<Question>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Highlights(Highlights value) =>
        new(
            default,
            Optional<Highlights>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Markdown(Markdown value) =>
        new(
            default,
            default,
            Optional<Markdown>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Summary(Summary value) =>
        new(
            default,
            default,
            default,
            Optional<Summary>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Html(Html value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<Html>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions RawHtml(RawHtml value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<RawHtml>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Links(Links value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Links>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Images(Images value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Images>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Screenshot(Screenshot value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Screenshot>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Json(Json value) =>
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
            Optional<Json>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions ChangeTracking(ChangeTracking value) =>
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
            default,
            Optional<ChangeTracking>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Branding(Branding value) =>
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
            default,
            default,
            Optional<Branding>.Some(value),
            default,
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Product(Product value) =>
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
            default,
            default,
            default,
            Optional<Product>.Some(value),
            default,
            default,
            default,
            default);

    public static FormatScrapeOptions Menu(Menu value) =>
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
            default,
            default,
            default,
            default,
            Optional<Menu>.Some(value),
            default,
            default,
            default);

    public static FormatScrapeOptions Audio(Audio value) =>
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
            default,
            default,
            default,
            default,
            default,
            Optional<Audio>.Some(value),
            default,
            default);

    public static FormatScrapeOptions Video(Video value) =>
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
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Video>.Some(value),
            default);

    internal static FormatScrapeOptions Unknown(JsonElement value) =>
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
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetQuestion([NotNullWhen(true)] out Question? value) => _questionValue.TryGetValue(out value);

    public bool TryGetHighlights([NotNullWhen(true)] out Highlights? value) => _highlightsValue.TryGetValue(out value);

    public bool TryGetMarkdown([NotNullWhen(true)] out Markdown? value) => _markdownValue.TryGetValue(out value);

    public bool TryGetSummary([NotNullWhen(true)] out Summary? value) => _summaryValue.TryGetValue(out value);

    public bool TryGetHtml([NotNullWhen(true)] out Html? value) => _htmlValue.TryGetValue(out value);

    public bool TryGetRawHtml([NotNullWhen(true)] out RawHtml? value) => _rawHtmlValue.TryGetValue(out value);

    public bool TryGetLinks([NotNullWhen(true)] out Links? value) => _linksValue.TryGetValue(out value);

    public bool TryGetImages([NotNullWhen(true)] out Images? value) => _imagesValue.TryGetValue(out value);

    public bool TryGetScreenshot([NotNullWhen(true)] out Screenshot? value) => _screenshotValue.TryGetValue(out value);

    public bool TryGetJson([NotNullWhen(true)] out Json? value) => _jsonValue.TryGetValue(out value);

    public bool TryGetChangeTracking([NotNullWhen(true)] out ChangeTracking? value) =>
        _changeTrackingValue.TryGetValue(out value);

    public bool TryGetBranding([NotNullWhen(true)] out Branding? value) => _brandingValue.TryGetValue(out value);

    public bool TryGetProduct([NotNullWhen(true)] out Product? value) => _productValue.TryGetValue(out value);

    public bool TryGetMenu([NotNullWhen(true)] out Menu? value) => _menuValue.TryGetValue(out value);

    public bool TryGetAudio([NotNullWhen(true)] out Audio? value) => _audioValue.TryGetValue(out value);

    public bool TryGetVideo([NotNullWhen(true)] out Video? value) => _videoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator FormatScrapeOptions(Question value) => Question(value);

    public static implicit operator FormatScrapeOptions(Highlights value) => Highlights(value);

    public static implicit operator FormatScrapeOptions(Markdown value) => Markdown(value);

    public static implicit operator FormatScrapeOptions(Summary value) => Summary(value);

    public static implicit operator FormatScrapeOptions(Html value) => Html(value);

    public static implicit operator FormatScrapeOptions(RawHtml value) => RawHtml(value);

    public static implicit operator FormatScrapeOptions(Links value) => Links(value);

    public static implicit operator FormatScrapeOptions(Images value) => Images(value);

    public static implicit operator FormatScrapeOptions(Screenshot value) => Screenshot(value);

    public static implicit operator FormatScrapeOptions(Json value) => Json(value);

    public static implicit operator FormatScrapeOptions(ChangeTracking value) => ChangeTracking(value);

    public static implicit operator FormatScrapeOptions(Branding value) => Branding(value);

    public static implicit operator FormatScrapeOptions(Product value) => Product(value);

    public static implicit operator FormatScrapeOptions(Menu value) => Menu(value);

    public static implicit operator FormatScrapeOptions(Audio value) => Audio(value);

    public static implicit operator FormatScrapeOptions(Video value) => Video(value);

    public TResult Match<TResult>(Func<Question, TResult> onQuestion,
        Func<Highlights, TResult> onHighlights,
        Func<Markdown, TResult> onMarkdown,
        Func<Summary, TResult> onSummary,
        Func<Html, TResult> onHtml,
        Func<RawHtml, TResult> onRawHtml,
        Func<Links, TResult> onLinks,
        Func<Images, TResult> onImages,
        Func<Screenshot, TResult> onScreenshot,
        Func<Json, TResult> onJson,
        Func<ChangeTracking, TResult> onChangeTracking,
        Func<Branding, TResult> onBranding,
        Func<Product, TResult> onProduct,
        Func<Menu, TResult> onMenu,
        Func<Audio, TResult> onAudio,
        Func<Video, TResult> onVideo,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetQuestion(out var questionValue) => onQuestion(questionValue),
            _ when TryGetHighlights(out var highlightsValue) => onHighlights(highlightsValue),
            _ when TryGetMarkdown(out var markdownValue) => onMarkdown(markdownValue),
            _ when TryGetSummary(out var summaryValue) => onSummary(summaryValue),
            _ when TryGetHtml(out var htmlValue) => onHtml(htmlValue),
            _ when TryGetRawHtml(out var rawHtmlValue) => onRawHtml(rawHtmlValue),
            _ when TryGetLinks(out var linksValue) => onLinks(linksValue),
            _ when TryGetImages(out var imagesValue) => onImages(imagesValue),
            _ when TryGetScreenshot(out var screenshotValue) => onScreenshot(screenshotValue),
            _ when TryGetJson(out var jsonValue) => onJson(jsonValue),
            _ when TryGetChangeTracking(out var changeTrackingValue) => onChangeTracking(changeTrackingValue),
            _ when TryGetBranding(out var brandingValue) => onBranding(brandingValue),
            _ when TryGetProduct(out var productValue) => onProduct(productValue),
            _ when TryGetMenu(out var menuValue) => onMenu(menuValue),
            _ when TryGetAudio(out var audioValue) => onAudio(audioValue),
            _ when TryGetVideo(out var videoValue) => onVideo(videoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(FormatScrapeOptions)} holds no value.")
        };

    public void Match(Action<Question> onQuestion,
        Action<Highlights> onHighlights,
        Action<Markdown> onMarkdown,
        Action<Summary> onSummary,
        Action<Html> onHtml,
        Action<RawHtml> onRawHtml,
        Action<Links> onLinks,
        Action<Images> onImages,
        Action<Screenshot> onScreenshot,
        Action<Json> onJson,
        Action<ChangeTracking> onChangeTracking,
        Action<Branding> onBranding,
        Action<Product> onProduct,
        Action<Menu> onMenu,
        Action<Audio> onAudio,
        Action<Video> onVideo,
        Action<JsonElement> otherwise)
    {
        if (TryGetQuestion(out var questionValue)) onQuestion(questionValue);
        else if (TryGetHighlights(out var highlightsValue)) onHighlights(highlightsValue);
        else if (TryGetMarkdown(out var markdownValue)) onMarkdown(markdownValue);
        else if (TryGetSummary(out var summaryValue)) onSummary(summaryValue);
        else if (TryGetHtml(out var htmlValue)) onHtml(htmlValue);
        else if (TryGetRawHtml(out var rawHtmlValue)) onRawHtml(rawHtmlValue);
        else if (TryGetLinks(out var linksValue)) onLinks(linksValue);
        else if (TryGetImages(out var imagesValue)) onImages(imagesValue);
        else if (TryGetScreenshot(out var screenshotValue)) onScreenshot(screenshotValue);
        else if (TryGetJson(out var jsonValue)) onJson(jsonValue);
        else if (TryGetChangeTracking(out var changeTrackingValue)) onChangeTracking(changeTrackingValue);
        else if (TryGetBranding(out var brandingValue)) onBranding(brandingValue);
        else if (TryGetProduct(out var productValue)) onProduct(productValue);
        else if (TryGetMenu(out var menuValue)) onMenu(menuValue);
        else if (TryGetAudio(out var audioValue)) onAudio(audioValue);
        else if (TryGetVideo(out var videoValue)) onVideo(videoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(FormatScrapeOptions)} holds no value.");
    }

    public virtual bool Equals(FormatScrapeOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetQuestion(out var value) => other.TryGetQuestion(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHighlights(out var value) => other.TryGetHighlights(out var otherValue)
                && value.ValueEquals(otherValue),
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
            _ when TryGetScreenshot(out var value) => other.TryGetScreenshot(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJson(out var value) => other.TryGetJson(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetChangeTracking(out var value) => other.TryGetChangeTracking(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetBranding(out var value) => other.TryGetBranding(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetProduct(out var value) => other.TryGetProduct(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMenu(out var value) => other.TryGetMenu(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAudio(out var value) => other.TryGetAudio(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetVideo(out var value) => other.TryGetVideo(out var otherValue)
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

        if (TryGetQuestion(out var questionValue))
        {
            hash.Add(0);
            hash.AddValue(questionValue);
        }
        else if (TryGetHighlights(out var highlightsValue))
        {
            hash.Add(1);
            hash.AddValue(highlightsValue);
        }
        else if (TryGetMarkdown(out var markdownValue))
        {
            hash.Add(2);
            hash.AddValue(markdownValue);
        }
        else if (TryGetSummary(out var summaryValue))
        {
            hash.Add(3);
            hash.AddValue(summaryValue);
        }
        else if (TryGetHtml(out var htmlValue))
        {
            hash.Add(4);
            hash.AddValue(htmlValue);
        }
        else if (TryGetRawHtml(out var rawHtmlValue))
        {
            hash.Add(5);
            hash.AddValue(rawHtmlValue);
        }
        else if (TryGetLinks(out var linksValue))
        {
            hash.Add(6);
            hash.AddValue(linksValue);
        }
        else if (TryGetImages(out var imagesValue))
        {
            hash.Add(7);
            hash.AddValue(imagesValue);
        }
        else if (TryGetScreenshot(out var screenshotValue))
        {
            hash.Add(8);
            hash.AddValue(screenshotValue);
        }
        else if (TryGetJson(out var jsonValue))
        {
            hash.Add(9);
            hash.AddValue(jsonValue);
        }
        else if (TryGetChangeTracking(out var changeTrackingValue))
        {
            hash.Add(10);
            hash.AddValue(changeTrackingValue);
        }
        else if (TryGetBranding(out var brandingValue))
        {
            hash.Add(11);
            hash.AddValue(brandingValue);
        }
        else if (TryGetProduct(out var productValue))
        {
            hash.Add(12);
            hash.AddValue(productValue);
        }
        else if (TryGetMenu(out var menuValue))
        {
            hash.Add(13);
            hash.AddValue(menuValue);
        }
        else if (TryGetAudio(out var audioValue))
        {
            hash.Add(14);
            hash.AddValue(audioValue);
        }
        else if (TryGetVideo(out var videoValue))
        {
            hash.Add(15);
            hash.AddValue(videoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(16);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class FormatScrapeOptionsConverter : JsonConverter<FormatScrapeOptions>
{
    public override FormatScrapeOptions Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Question>(root, options, out var questionValue))
        {
            return FormatScrapeOptions.Question(questionValue);
        }
        if (JsonSerializer.TryDeserialize<Highlights>(root, options, out var highlightsValue))
        {
            return FormatScrapeOptions.Highlights(highlightsValue);
        }
        if (JsonSerializer.TryDeserialize<Markdown>(root, options, out var markdownValue))
        {
            return FormatScrapeOptions.Markdown(markdownValue);
        }
        if (JsonSerializer.TryDeserialize<Summary>(root, options, out var summaryValue))
        {
            return FormatScrapeOptions.Summary(summaryValue);
        }
        if (JsonSerializer.TryDeserialize<Html>(root, options, out var htmlValue))
        {
            return FormatScrapeOptions.Html(htmlValue);
        }
        if (JsonSerializer.TryDeserialize<RawHtml>(root, options, out var rawHtmlValue))
        {
            return FormatScrapeOptions.RawHtml(rawHtmlValue);
        }
        if (JsonSerializer.TryDeserialize<Links>(root, options, out var linksValue))
        {
            return FormatScrapeOptions.Links(linksValue);
        }
        if (JsonSerializer.TryDeserialize<Images>(root, options, out var imagesValue))
        {
            return FormatScrapeOptions.Images(imagesValue);
        }
        if (JsonSerializer.TryDeserialize<Screenshot>(root, options, out var screenshotValue))
        {
            return FormatScrapeOptions.Screenshot(screenshotValue);
        }
        if (JsonSerializer.TryDeserialize<Json>(root, options, out var jsonValue))
        {
            return FormatScrapeOptions.Json(jsonValue);
        }
        if (JsonSerializer.TryDeserialize<ChangeTracking>(root, options, out var changeTrackingValue))
        {
            return FormatScrapeOptions.ChangeTracking(changeTrackingValue);
        }
        if (JsonSerializer.TryDeserialize<Branding>(root, options, out var brandingValue))
        {
            return FormatScrapeOptions.Branding(brandingValue);
        }
        if (JsonSerializer.TryDeserialize<Product>(root, options, out var productValue))
        {
            return FormatScrapeOptions.Product(productValue);
        }
        if (JsonSerializer.TryDeserialize<Menu>(root, options, out var menuValue))
        {
            return FormatScrapeOptions.Menu(menuValue);
        }
        if (JsonSerializer.TryDeserialize<Audio>(root, options, out var audioValue))
        {
            return FormatScrapeOptions.Audio(audioValue);
        }
        if (JsonSerializer.TryDeserialize<Video>(root, options, out var videoValue))
        {
            return FormatScrapeOptions.Video(videoValue);
        }
        return FormatScrapeOptions.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, FormatScrapeOptions value, JsonSerializerOptions options)
    {
        if (value.TryGetQuestion(out var questionValue))
        {
            JsonSerializer.Serialize(writer, questionValue, options);
        }
        else if (value.TryGetHighlights(out var highlightsValue))
        {
            JsonSerializer.Serialize(writer, highlightsValue, options);
        }
        else if (value.TryGetMarkdown(out var markdownValue))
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
        else if (value.TryGetScreenshot(out var screenshotValue))
        {
            JsonSerializer.Serialize(writer, screenshotValue, options);
        }
        else if (value.TryGetJson(out var jsonValue))
        {
            JsonSerializer.Serialize(writer, jsonValue, options);
        }
        else if (value.TryGetChangeTracking(out var changeTrackingValue))
        {
            JsonSerializer.Serialize(writer, changeTrackingValue, options);
        }
        else if (value.TryGetBranding(out var brandingValue))
        {
            JsonSerializer.Serialize(writer, brandingValue, options);
        }
        else if (value.TryGetProduct(out var productValue))
        {
            JsonSerializer.Serialize(writer, productValue, options);
        }
        else if (value.TryGetMenu(out var menuValue))
        {
            JsonSerializer.Serialize(writer, menuValue, options);
        }
        else if (value.TryGetAudio(out var audioValue))
        {
            JsonSerializer.Serialize(writer, audioValue, options);
        }
        else if (value.TryGetVideo(out var videoValue))
        {
            JsonSerializer.Serialize(writer, videoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(FormatScrapeOptions)} contains no valid value to serialize.");
        }
    }
}
