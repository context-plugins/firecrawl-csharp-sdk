using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class ExtractDataError : ApiError
{
    private readonly Optional<Extract400ErrorExtractData> _extract400ErrorExtractDataValue;

    private readonly Optional<Extract500ErrorExtractData> _extract500ErrorExtractDataValue;

    private ExtractDataError(Optional<Extract400ErrorExtractData> extract400ErrorExtractDataValue,
        Optional<Extract500ErrorExtractData> extract500ErrorExtractDataValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _extract400ErrorExtractDataValue = extract400ErrorExtractDataValue;
        _extract500ErrorExtractDataValue = extract500ErrorExtractDataValue;
    }

    private static ExtractDataError AsExtract400ErrorExtractData(Extract400ErrorExtractData value) =>
        new(Optional<Extract400ErrorExtractData>.Some(value), default, default);

    private static ExtractDataError AsExtract500ErrorExtractData(Extract500ErrorExtractData value) =>
        new(default, Optional<Extract500ErrorExtractData>.Some(value), default);

    private static ExtractDataError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetExtract400ErrorExtractData([NotNullWhen(true)] out Extract400ErrorExtractData? value) =>
        _extract400ErrorExtractDataValue.TryGetValue(out value);

    public bool TryGetExtract500ErrorExtractData([NotNullWhen(true)] out Extract500ErrorExtractData? value) =>
        _extract500ErrorExtractDataValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Extract400ErrorExtractData, TResult> onExtract400ErrorExtractData,
        Func<Extract500ErrorExtractData, TResult> onExtract500ErrorExtractData,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetExtract400ErrorExtractData(
                out var extract400ErrorExtractDataValue) => onExtract400ErrorExtractData(
                extract400ErrorExtractDataValue),
            _ when TryGetExtract500ErrorExtractData(
                out var extract500ErrorExtractDataValue) => onExtract500ErrorExtractData(
                extract500ErrorExtractDataValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ExtractDataError)} holds no value.")
        };

    public void Match(Action<Extract400ErrorExtractData> onExtract400ErrorExtractData,
        Action<Extract500ErrorExtractData> onExtract500ErrorExtractData,
        Action<RawError> otherwise)
    {
        if (TryGetExtract400ErrorExtractData(out var extract400ErrorExtractDataValue)) onExtract400ErrorExtractData(
            extract400ErrorExtractDataValue);
        else if (TryGetExtract500ErrorExtractData(
            out var extract500ErrorExtractDataValue)) onExtract500ErrorExtractData(extract500ErrorExtractDataValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ExtractDataError)} holds no value.");
    }

    private static Task<ExtractDataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Extract400ErrorExtractData>().As(AsExtract400ErrorExtractData),
            500 => response.Json<Extract500ErrorExtractData>().As(AsExtract500ErrorExtractData),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ExtractDataError> Response { get; } = new(Create);
}
