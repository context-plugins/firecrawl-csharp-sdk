using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(MonitorTargetConverter))]
public record MonitorTarget
{
    private readonly Optional<ScrapeTarget> _scrapeTargetValue;

    private readonly Optional<CrawlTarget> _crawlTargetValue;

    private readonly Optional<SearchTarget> _searchTargetValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private MonitorTarget(Optional<ScrapeTarget> scrapeTargetValue,
        Optional<CrawlTarget> crawlTargetValue,
        Optional<SearchTarget> searchTargetValue,
        Optional<UnknownArm> unknownValue)
    {
        _scrapeTargetValue = scrapeTargetValue;
        _crawlTargetValue = crawlTargetValue;
        _searchTargetValue = searchTargetValue;
        _unknownValue = unknownValue;
    }

    public static MonitorTarget ScrapeTarget(ScrapeTarget value) =>
        new(Optional<ScrapeTarget>.Some(value), default, default, default);

    public static MonitorTarget CrawlTarget(CrawlTarget value) =>
        new(default, Optional<CrawlTarget>.Some(value), default, default);

    public static MonitorTarget SearchTarget(SearchTarget value) =>
        new(default, default, Optional<SearchTarget>.Some(value), default);

    internal static MonitorTarget Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetScrapeTarget([NotNullWhen(true)] out ScrapeTarget? value) =>
        _scrapeTargetValue.TryGetValue(out value);

    public bool TryGetCrawlTarget([NotNullWhen(true)] out CrawlTarget? value) =>
        _crawlTargetValue.TryGetValue(out value);

    public bool TryGetSearchTarget([NotNullWhen(true)] out SearchTarget? value) =>
        _searchTargetValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator MonitorTarget(ScrapeTarget value) => ScrapeTarget(value);

    public static implicit operator MonitorTarget(CrawlTarget value) => CrawlTarget(value);

    public static implicit operator MonitorTarget(SearchTarget value) => SearchTarget(value);

    public TResult Match<TResult>(Func<ScrapeTarget, TResult> onScrapeTarget,
        Func<CrawlTarget, TResult> onCrawlTarget,
        Func<SearchTarget, TResult> onSearchTarget,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetScrapeTarget(out var scrapeTargetValue) => onScrapeTarget(scrapeTargetValue),
            _ when TryGetCrawlTarget(out var crawlTargetValue) => onCrawlTarget(crawlTargetValue),
            _ when TryGetSearchTarget(out var searchTargetValue) => onSearchTarget(searchTargetValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(MonitorTarget)} holds no value.")
        };

    public void Match(Action<ScrapeTarget> onScrapeTarget,
        Action<CrawlTarget> onCrawlTarget,
        Action<SearchTarget> onSearchTarget,
        Action<JsonElement> otherwise)
    {
        if (TryGetScrapeTarget(out var scrapeTargetValue)) onScrapeTarget(scrapeTargetValue);
        else if (TryGetCrawlTarget(out var crawlTargetValue)) onCrawlTarget(crawlTargetValue);
        else if (TryGetSearchTarget(out var searchTargetValue)) onSearchTarget(searchTargetValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(MonitorTarget)} holds no value.");
    }

    public virtual bool Equals(MonitorTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetScrapeTarget(out var value) => other.TryGetScrapeTarget(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCrawlTarget(out var value) => other.TryGetCrawlTarget(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetSearchTarget(out var value) => other.TryGetSearchTarget(out var otherValue)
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

        if (TryGetScrapeTarget(out var scrapeTargetValue))
        {
            hash.Add(0);
            hash.AddValue(scrapeTargetValue);
        }
        else if (TryGetCrawlTarget(out var crawlTargetValue))
        {
            hash.Add(1);
            hash.AddValue(crawlTargetValue);
        }
        else if (TryGetSearchTarget(out var searchTargetValue))
        {
            hash.Add(2);
            hash.AddValue(searchTargetValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class MonitorTargetConverter : JsonConverter<MonitorTarget>
{
    public override MonitorTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ScrapeTarget>(root, options, out var scrapeTargetValue))
        {
            return MonitorTarget.ScrapeTarget(scrapeTargetValue);
        }
        if (JsonSerializer.TryDeserialize<CrawlTarget>(root, options, out var crawlTargetValue))
        {
            return MonitorTarget.CrawlTarget(crawlTargetValue);
        }
        if (JsonSerializer.TryDeserialize<SearchTarget>(root, options, out var searchTargetValue))
        {
            return MonitorTarget.SearchTarget(searchTargetValue);
        }
        return MonitorTarget.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, MonitorTarget value, JsonSerializerOptions options)
    {
        if (value.TryGetScrapeTarget(out var scrapeTargetValue))
        {
            JsonSerializer.Serialize(writer, scrapeTargetValue, options);
        }
        else if (value.TryGetCrawlTarget(out var crawlTargetValue))
        {
            JsonSerializer.Serialize(writer, crawlTargetValue, options);
        }
        else if (value.TryGetSearchTarget(out var searchTargetValue))
        {
            JsonSerializer.Serialize(writer, searchTargetValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(MonitorTarget)} contains no valid value to serialize.");
        }
    }
}
