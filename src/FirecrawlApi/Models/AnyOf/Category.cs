using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(CategoryConverter))]
public record Category
{
    private readonly Optional<GitHub> _gitHubValue;

    private readonly Optional<Research> _researchValue;

    private readonly Optional<Pdf> _pdfValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Category(Optional<GitHub> gitHubValue,
        Optional<Research> researchValue,
        Optional<Pdf> pdfValue,
        Optional<UnknownArm> unknownValue)
    {
        _gitHubValue = gitHubValue;
        _researchValue = researchValue;
        _pdfValue = pdfValue;
        _unknownValue = unknownValue;
    }

    public static Category GitHub(GitHub value) => new(Optional<GitHub>.Some(value), default, default, default);

    public static Category Research(Research value) => new(default, Optional<Research>.Some(value), default, default);

    public static Category Pdf(Pdf value) => new(default, default, Optional<Pdf>.Some(value), default);

    internal static Category Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGitHub([NotNullWhen(true)] out GitHub? value) => _gitHubValue.TryGetValue(out value);

    public bool TryGetResearch([NotNullWhen(true)] out Research? value) => _researchValue.TryGetValue(out value);

    public bool TryGetPdf([NotNullWhen(true)] out Pdf? value) => _pdfValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Category(GitHub value) => GitHub(value);

    public static implicit operator Category(Research value) => Research(value);

    public static implicit operator Category(Pdf value) => Pdf(value);

    public TResult Match<TResult>(Func<GitHub, TResult> onGitHub,
        Func<Research, TResult> onResearch,
        Func<Pdf, TResult> onPdf,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGitHub(out var gitHubValue) => onGitHub(gitHubValue),
            _ when TryGetResearch(out var researchValue) => onResearch(researchValue),
            _ when TryGetPdf(out var pdfValue) => onPdf(pdfValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Category)} holds no value.")
        };

    public void Match(Action<GitHub> onGitHub,
        Action<Research> onResearch,
        Action<Pdf> onPdf,
        Action<JsonElement> otherwise)
    {
        if (TryGetGitHub(out var gitHubValue)) onGitHub(gitHubValue);
        else if (TryGetResearch(out var researchValue)) onResearch(researchValue);
        else if (TryGetPdf(out var pdfValue)) onPdf(pdfValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Category)} holds no value.");
    }

    public virtual bool Equals(Category? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetGitHub(out var value) => other.TryGetGitHub(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetResearch(out var value) => other.TryGetResearch(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetPdf(out var value) => other.TryGetPdf(out var otherValue)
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

        if (TryGetGitHub(out var gitHubValue))
        {
            hash.Add(0);
            hash.AddValue(gitHubValue);
        }
        else if (TryGetResearch(out var researchValue))
        {
            hash.Add(1);
            hash.AddValue(researchValue);
        }
        else if (TryGetPdf(out var pdfValue))
        {
            hash.Add(2);
            hash.AddValue(pdfValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CategoryConverter : JsonConverter<Category>
{
    public override Category Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<GitHub>(root, options, out var gitHubValue))
        {
            return Category.GitHub(gitHubValue);
        }
        if (JsonSerializer.TryDeserialize<Research>(root, options, out var researchValue))
        {
            return Category.Research(researchValue);
        }
        if (JsonSerializer.TryDeserialize<Pdf>(root, options, out var pdfValue))
        {
            return Category.Pdf(pdfValue);
        }
        return Category.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Category value, JsonSerializerOptions options)
    {
        if (value.TryGetGitHub(out var gitHubValue))
        {
            JsonSerializer.Serialize(writer, gitHubValue, options);
        }
        else if (value.TryGetResearch(out var researchValue))
        {
            JsonSerializer.Serialize(writer, researchValue, options);
        }
        else if (value.TryGetPdf(out var pdfValue))
        {
            JsonSerializer.Serialize(writer, pdfValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Category)} contains no valid value to serialize.");
        }
    }
}
