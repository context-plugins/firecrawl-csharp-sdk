using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

/// <summary>
/// Redact personally identifiable information from returned markdown. Pass <c>true</c> to use defaults, or an object to tune mode, entities, and replacement style.
/// </summary>
[JsonConverter(typeof(RedactPiiConverter))]
public record RedactPii
{
    private readonly Optional<bool> _boolValue;

    private readonly Optional<RedactPiiOptions> _redactPiiOptionsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private RedactPii(Optional<bool> boolValue,
        Optional<RedactPiiOptions> redactPiiOptionsValue,
        Optional<UnknownArm> unknownValue)
    {
        _boolValue = boolValue;
        _redactPiiOptionsValue = redactPiiOptionsValue;
        _unknownValue = unknownValue;
    }

    public static RedactPii Bool(bool value) => new(Optional<bool>.Some(value), default, default);

    public static RedactPii RedactPiiOptions(RedactPiiOptions value) =>
        new(default, Optional<RedactPiiOptions>.Some(value), default);

    internal static RedactPii Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetBool(out bool value) => _boolValue.TryGetValue(out value);

    public bool TryGetRedactPiiOptions([NotNullWhen(true)] out RedactPiiOptions? value) =>
        _redactPiiOptionsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator RedactPii(bool value) => Bool(value);

    public static implicit operator RedactPii(RedactPiiOptions value) => RedactPiiOptions(value);

    public TResult Match<TResult>(Func<bool, TResult> onBool,
        Func<RedactPiiOptions, TResult> onRedactPiiOptions,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBool(out var boolValue) => onBool(boolValue),
            _ when TryGetRedactPiiOptions(out var redactPiiOptionsValue) => onRedactPiiOptions(redactPiiOptionsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(RedactPii)} holds no value.")
        };

    public void Match(Action<bool> onBool, Action<RedactPiiOptions> onRedactPiiOptions, Action<JsonElement> otherwise)
    {
        if (TryGetBool(out var boolValue)) onBool(boolValue);
        else if (TryGetRedactPiiOptions(out var redactPiiOptionsValue)) onRedactPiiOptions(redactPiiOptionsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(RedactPii)} holds no value.");
    }

    public virtual bool Equals(RedactPii? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetBool(out var value) => other.TryGetBool(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRedactPiiOptions(out var value) => other.TryGetRedactPiiOptions(out var otherValue)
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

        if (TryGetBool(out var boolValue))
        {
            hash.Add(0);
            hash.AddValue(boolValue);
        }
        else if (TryGetRedactPiiOptions(out var redactPiiOptionsValue))
        {
            hash.Add(1);
            hash.AddValue(redactPiiOptionsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class RedactPiiConverter : JsonConverter<RedactPii>
{
    public override RedactPii Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<bool>(root, options, out var boolValue))
        {
            return RedactPii.Bool(boolValue);
        }
        if (JsonSerializer.TryDeserialize<RedactPiiOptions>(root, options, out var redactPiiOptionsValue))
        {
            return RedactPii.RedactPiiOptions(redactPiiOptionsValue);
        }
        return RedactPii.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, RedactPii value, JsonSerializerOptions options)
    {
        if (value.TryGetBool(out var boolValue))
        {
            JsonSerializer.Serialize(writer, boolValue, options);
        }
        else if (value.TryGetRedactPiiOptions(out var redactPiiOptionsValue))
        {
            JsonSerializer.Serialize(writer, redactPiiOptionsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(RedactPii)} contains no valid value to serialize.");
        }
    }
}
