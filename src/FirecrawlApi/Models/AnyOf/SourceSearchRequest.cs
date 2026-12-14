using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(SourceSearchRequestConverter))]
public record SourceSearchRequest
{
    private readonly Optional<Web> _webValue;

    private readonly Optional<Images> _imagesValue;

    private readonly Optional<News> _newsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SourceSearchRequest(Optional<Web> webValue,
        Optional<Images> imagesValue,
        Optional<News> newsValue,
        Optional<UnknownArm> unknownValue)
    {
        _webValue = webValue;
        _imagesValue = imagesValue;
        _newsValue = newsValue;
        _unknownValue = unknownValue;
    }

    public static SourceSearchRequest Web(Web value) => new(Optional<Web>.Some(value), default, default, default);

    public static SourceSearchRequest Images(Images value) =>
        new(default, Optional<Images>.Some(value), default, default);

    public static SourceSearchRequest News(News value) => new(default, default, Optional<News>.Some(value), default);

    internal static SourceSearchRequest Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetWeb([NotNullWhen(true)] out Web? value) => _webValue.TryGetValue(out value);

    public bool TryGetImages([NotNullWhen(true)] out Images? value) => _imagesValue.TryGetValue(out value);

    public bool TryGetNews([NotNullWhen(true)] out News? value) => _newsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SourceSearchRequest(Web value) => Web(value);

    public static implicit operator SourceSearchRequest(Images value) => Images(value);

    public static implicit operator SourceSearchRequest(News value) => News(value);

    public TResult Match<TResult>(Func<Web, TResult> onWeb,
        Func<Images, TResult> onImages,
        Func<News, TResult> onNews,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetWeb(out var webValue) => onWeb(webValue),
            _ when TryGetImages(out var imagesValue) => onImages(imagesValue),
            _ when TryGetNews(out var newsValue) => onNews(newsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(SourceSearchRequest)} holds no value.")
        };

    public void Match(Action<Web> onWeb, Action<Images> onImages, Action<News> onNews, Action<JsonElement> otherwise)
    {
        if (TryGetWeb(out var webValue)) onWeb(webValue);
        else if (TryGetImages(out var imagesValue)) onImages(imagesValue);
        else if (TryGetNews(out var newsValue)) onNews(newsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SourceSearchRequest)} holds no value.");
    }

    public virtual bool Equals(SourceSearchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetWeb(out var value) => other.TryGetWeb(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetImages(out var value) => other.TryGetImages(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetNews(out var value) => other.TryGetNews(out var otherValue)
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

        if (TryGetWeb(out var webValue))
        {
            hash.Add(0);
            hash.AddValue(webValue);
        }
        else if (TryGetImages(out var imagesValue))
        {
            hash.Add(1);
            hash.AddValue(imagesValue);
        }
        else if (TryGetNews(out var newsValue))
        {
            hash.Add(2);
            hash.AddValue(newsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SourceSearchRequestConverter : JsonConverter<SourceSearchRequest>
{
    public override SourceSearchRequest Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Web>(root, options, out var webValue))
        {
            return SourceSearchRequest.Web(webValue);
        }
        if (JsonSerializer.TryDeserialize<Images>(root, options, out var imagesValue))
        {
            return SourceSearchRequest.Images(imagesValue);
        }
        if (JsonSerializer.TryDeserialize<News>(root, options, out var newsValue))
        {
            return SourceSearchRequest.News(newsValue);
        }
        return SourceSearchRequest.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, SourceSearchRequest value, JsonSerializerOptions options)
    {
        if (value.TryGetWeb(out var webValue))
        {
            JsonSerializer.Serialize(writer, webValue, options);
        }
        else if (value.TryGetImages(out var imagesValue))
        {
            JsonSerializer.Serialize(writer, imagesValue, options);
        }
        else if (value.TryGetNews(out var newsValue))
        {
            JsonSerializer.Serialize(writer, newsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(SourceSearchRequest)} contains no valid value to serialize.");
        }
    }
}
