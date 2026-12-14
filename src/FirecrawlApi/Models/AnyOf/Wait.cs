using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(WaitConverter))]
public record Wait
{
    private readonly Optional<WaitByDuration> _waitByDurationValue;

    private readonly Optional<WaitForElement> _waitForElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Wait(Optional<WaitByDuration> waitByDurationValue,
        Optional<WaitForElement> waitForElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _waitByDurationValue = waitByDurationValue;
        _waitForElementValue = waitForElementValue;
        _unknownValue = unknownValue;
    }

    public static Wait WaitByDuration(WaitByDuration value) =>
        new(Optional<WaitByDuration>.Some(value), default, default);

    public static Wait WaitForElement(WaitForElement value) =>
        new(default, Optional<WaitForElement>.Some(value), default);

    internal static Wait Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetWaitByDuration([NotNullWhen(true)] out WaitByDuration? value) =>
        _waitByDurationValue.TryGetValue(out value);

    public bool TryGetWaitForElement([NotNullWhen(true)] out WaitForElement? value) =>
        _waitForElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Wait(WaitByDuration value) => WaitByDuration(value);

    public static implicit operator Wait(WaitForElement value) => WaitForElement(value);

    public TResult Match<TResult>(Func<WaitByDuration, TResult> onWaitByDuration,
        Func<WaitForElement, TResult> onWaitForElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetWaitByDuration(out var waitByDurationValue) => onWaitByDuration(waitByDurationValue),
            _ when TryGetWaitForElement(out var waitForElementValue) => onWaitForElement(waitForElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Wait)} holds no value.")
        };

    public void Match(Action<WaitByDuration> onWaitByDuration,
        Action<WaitForElement> onWaitForElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetWaitByDuration(out var waitByDurationValue)) onWaitByDuration(waitByDurationValue);
        else if (TryGetWaitForElement(out var waitForElementValue)) onWaitForElement(waitForElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Wait)} holds no value.");
    }

    public virtual bool Equals(Wait? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetWaitByDuration(out var value) => other.TryGetWaitByDuration(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetWaitForElement(out var value) => other.TryGetWaitForElement(out var otherValue)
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

        if (TryGetWaitByDuration(out var waitByDurationValue))
        {
            hash.Add(0);
            hash.AddValue(waitByDurationValue);
        }
        else if (TryGetWaitForElement(out var waitForElementValue))
        {
            hash.Add(1);
            hash.AddValue(waitForElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class WaitConverter : JsonConverter<Wait>
{
    public override Wait Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<WaitByDuration>(root, options, out var waitByDurationValue))
        {
            return Wait.WaitByDuration(waitByDurationValue);
        }
        if (JsonSerializer.TryDeserialize<WaitForElement>(root, options, out var waitForElementValue))
        {
            return Wait.WaitForElement(waitForElementValue);
        }
        return Wait.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Wait value, JsonSerializerOptions options)
    {
        if (value.TryGetWaitByDuration(out var waitByDurationValue))
        {
            JsonSerializer.Serialize(writer, waitByDurationValue, options);
        }
        else if (value.TryGetWaitForElement(out var waitForElementValue))
        {
            JsonSerializer.Serialize(writer, waitForElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Wait)} contains no valid value to serialize.");
        }
    }
}
