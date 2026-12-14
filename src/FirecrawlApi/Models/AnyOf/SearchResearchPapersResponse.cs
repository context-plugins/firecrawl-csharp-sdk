using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Models.AnyOf;

[JsonConverter(typeof(SearchResearchPapersResponseConverter))]
public record SearchResearchPapersResponse
{
    private readonly Optional<ResearchReadPaperResponse> _researchReadPaperResponseValue;

    private readonly Optional<ResearchPaperMetadataResponse> _researchPaperMetadataResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SearchResearchPapersResponse(Optional<ResearchReadPaperResponse> researchReadPaperResponseValue,
        Optional<ResearchPaperMetadataResponse> researchPaperMetadataResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _researchReadPaperResponseValue = researchReadPaperResponseValue;
        _researchPaperMetadataResponseValue = researchPaperMetadataResponseValue;
        _unknownValue = unknownValue;
    }

    public static SearchResearchPapersResponse ResearchReadPaperResponse(ResearchReadPaperResponse value) =>
        new(Optional<ResearchReadPaperResponse>.Some(value), default, default);

    public static SearchResearchPapersResponse ResearchPaperMetadataResponse(ResearchPaperMetadataResponse value) =>
        new(default, Optional<ResearchPaperMetadataResponse>.Some(value), default);

    internal static SearchResearchPapersResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetResearchReadPaperResponse([NotNullWhen(true)] out ResearchReadPaperResponse? value) =>
        _researchReadPaperResponseValue.TryGetValue(out value);

    public bool TryGetResearchPaperMetadataResponse([NotNullWhen(true)] out ResearchPaperMetadataResponse? value) =>
        _researchPaperMetadataResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SearchResearchPapersResponse(ResearchReadPaperResponse value) =>
        ResearchReadPaperResponse(value);

    public static implicit operator SearchResearchPapersResponse(ResearchPaperMetadataResponse value) =>
        ResearchPaperMetadataResponse(value);

    public TResult Match<TResult>(Func<ResearchReadPaperResponse, TResult> onResearchReadPaperResponse,
        Func<ResearchPaperMetadataResponse, TResult> onResearchPaperMetadataResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetResearchReadPaperResponse(
                out var researchReadPaperResponseValue) => onResearchReadPaperResponse(researchReadPaperResponseValue),
            _ when TryGetResearchPaperMetadataResponse(
                out var researchPaperMetadataResponseValue) => onResearchPaperMetadataResponse(
                researchPaperMetadataResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(SearchResearchPapersResponse)} holds no value.")
        };

    public void Match(Action<ResearchReadPaperResponse> onResearchReadPaperResponse,
        Action<ResearchPaperMetadataResponse> onResearchPaperMetadataResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetResearchReadPaperResponse(out var researchReadPaperResponseValue)) onResearchReadPaperResponse(
            researchReadPaperResponseValue);
        else if (TryGetResearchPaperMetadataResponse(
            out var researchPaperMetadataResponseValue)) onResearchPaperMetadataResponse(
            researchPaperMetadataResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SearchResearchPapersResponse)} holds no value.");
    }

    public virtual bool Equals(SearchResearchPapersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetResearchReadPaperResponse(out var value) => other.TryGetResearchReadPaperResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetResearchPaperMetadataResponse(out var value) => other.TryGetResearchPaperMetadataResponse(
                    out var otherValue)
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

        if (TryGetResearchReadPaperResponse(out var researchReadPaperResponseValue))
        {
            hash.Add(0);
            hash.AddValue(researchReadPaperResponseValue);
        }
        else if (TryGetResearchPaperMetadataResponse(out var researchPaperMetadataResponseValue))
        {
            hash.Add(1);
            hash.AddValue(researchPaperMetadataResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SearchResearchPapersResponseConverter : JsonConverter<SearchResearchPapersResponse>
{
    public override SearchResearchPapersResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ResearchReadPaperResponse>(
            root,
            options,
            out var researchReadPaperResponseValue))
        {
            return SearchResearchPapersResponse.ResearchReadPaperResponse(researchReadPaperResponseValue);
        }
        if (JsonSerializer.TryDeserialize<ResearchPaperMetadataResponse>(
            root,
            options,
            out var researchPaperMetadataResponseValue))
        {
            return SearchResearchPapersResponse.ResearchPaperMetadataResponse(researchPaperMetadataResponseValue);
        }
        return SearchResearchPapersResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, SearchResearchPapersResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetResearchReadPaperResponse(out var researchReadPaperResponseValue))
        {
            JsonSerializer.Serialize(writer, researchReadPaperResponseValue, options);
        }
        else if (value.TryGetResearchPaperMetadataResponse(out var researchPaperMetadataResponseValue))
        {
            JsonSerializer.Serialize(writer, researchPaperMetadataResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(SearchResearchPapersResponse)} contains no valid value to serialize.");
        }
    }
}
