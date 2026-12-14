using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetBatchScrapeErrorsError : ApiError
{
    private readonly Optional<BatchScrapeErrors402ErrorGetBatchScrapeErrors> _batchScrapeErrors402ErrorGetBatchScrapeErrorsValue;

    private readonly Optional<BatchScrapeErrors429ErrorGetBatchScrapeErrors> _batchScrapeErrors429ErrorGetBatchScrapeErrorsValue;

    private readonly Optional<BatchScrapeErrors500ErrorGetBatchScrapeErrors> _batchScrapeErrors500ErrorGetBatchScrapeErrorsValue;

    private GetBatchScrapeErrorsError(Optional<BatchScrapeErrors402ErrorGetBatchScrapeErrors> batchScrapeErrors402ErrorGetBatchScrapeErrorsValue,
        Optional<BatchScrapeErrors429ErrorGetBatchScrapeErrors> batchScrapeErrors429ErrorGetBatchScrapeErrorsValue,
        Optional<BatchScrapeErrors500ErrorGetBatchScrapeErrors> batchScrapeErrors500ErrorGetBatchScrapeErrorsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _batchScrapeErrors402ErrorGetBatchScrapeErrorsValue = batchScrapeErrors402ErrorGetBatchScrapeErrorsValue;
        _batchScrapeErrors429ErrorGetBatchScrapeErrorsValue = batchScrapeErrors429ErrorGetBatchScrapeErrorsValue;
        _batchScrapeErrors500ErrorGetBatchScrapeErrorsValue = batchScrapeErrors500ErrorGetBatchScrapeErrorsValue;
    }

    private static GetBatchScrapeErrorsError AsBatchScrapeErrors402ErrorGetBatchScrapeErrors(BatchScrapeErrors402ErrorGetBatchScrapeErrors value) =>
        new(Optional<BatchScrapeErrors402ErrorGetBatchScrapeErrors>.Some(value), default, default, default);

    private static GetBatchScrapeErrorsError AsBatchScrapeErrors429ErrorGetBatchScrapeErrors(BatchScrapeErrors429ErrorGetBatchScrapeErrors value) =>
        new(default, Optional<BatchScrapeErrors429ErrorGetBatchScrapeErrors>.Some(value), default, default);

    private static GetBatchScrapeErrorsError AsBatchScrapeErrors500ErrorGetBatchScrapeErrors(BatchScrapeErrors500ErrorGetBatchScrapeErrors value) =>
        new(default, default, Optional<BatchScrapeErrors500ErrorGetBatchScrapeErrors>.Some(value), default);

    private static GetBatchScrapeErrorsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBatchScrapeErrors402ErrorGetBatchScrapeErrors([NotNullWhen(true)] out BatchScrapeErrors402ErrorGetBatchScrapeErrors? value) =>
        _batchScrapeErrors402ErrorGetBatchScrapeErrorsValue.TryGetValue(out value);

    public bool TryGetBatchScrapeErrors429ErrorGetBatchScrapeErrors([NotNullWhen(true)] out BatchScrapeErrors429ErrorGetBatchScrapeErrors? value) =>
        _batchScrapeErrors429ErrorGetBatchScrapeErrorsValue.TryGetValue(out value);

    public bool TryGetBatchScrapeErrors500ErrorGetBatchScrapeErrors([NotNullWhen(true)] out BatchScrapeErrors500ErrorGetBatchScrapeErrors? value) =>
        _batchScrapeErrors500ErrorGetBatchScrapeErrorsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BatchScrapeErrors402ErrorGetBatchScrapeErrors, TResult> onBatchScrapeErrors402ErrorGetBatchScrapeErrors,
        Func<BatchScrapeErrors429ErrorGetBatchScrapeErrors, TResult> onBatchScrapeErrors429ErrorGetBatchScrapeErrors,
        Func<BatchScrapeErrors500ErrorGetBatchScrapeErrors, TResult> onBatchScrapeErrors500ErrorGetBatchScrapeErrors,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBatchScrapeErrors402ErrorGetBatchScrapeErrors(
                out var batchScrapeErrors402ErrorGetBatchScrapeErrorsValue) => onBatchScrapeErrors402ErrorGetBatchScrapeErrors(
                batchScrapeErrors402ErrorGetBatchScrapeErrorsValue),
            _ when TryGetBatchScrapeErrors429ErrorGetBatchScrapeErrors(
                out var batchScrapeErrors429ErrorGetBatchScrapeErrorsValue) => onBatchScrapeErrors429ErrorGetBatchScrapeErrors(
                batchScrapeErrors429ErrorGetBatchScrapeErrorsValue),
            _ when TryGetBatchScrapeErrors500ErrorGetBatchScrapeErrors(
                out var batchScrapeErrors500ErrorGetBatchScrapeErrorsValue) => onBatchScrapeErrors500ErrorGetBatchScrapeErrors(
                batchScrapeErrors500ErrorGetBatchScrapeErrorsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetBatchScrapeErrorsError)} holds no value.")
        };

    public void Match(Action<BatchScrapeErrors402ErrorGetBatchScrapeErrors> onBatchScrapeErrors402ErrorGetBatchScrapeErrors,
        Action<BatchScrapeErrors429ErrorGetBatchScrapeErrors> onBatchScrapeErrors429ErrorGetBatchScrapeErrors,
        Action<BatchScrapeErrors500ErrorGetBatchScrapeErrors> onBatchScrapeErrors500ErrorGetBatchScrapeErrors,
        Action<RawError> otherwise)
    {
        if (TryGetBatchScrapeErrors402ErrorGetBatchScrapeErrors(
            out var batchScrapeErrors402ErrorGetBatchScrapeErrorsValue)) onBatchScrapeErrors402ErrorGetBatchScrapeErrors(
            batchScrapeErrors402ErrorGetBatchScrapeErrorsValue);
        else if (TryGetBatchScrapeErrors429ErrorGetBatchScrapeErrors(
            out var batchScrapeErrors429ErrorGetBatchScrapeErrorsValue)) onBatchScrapeErrors429ErrorGetBatchScrapeErrors(
            batchScrapeErrors429ErrorGetBatchScrapeErrorsValue);
        else if (TryGetBatchScrapeErrors500ErrorGetBatchScrapeErrors(
            out var batchScrapeErrors500ErrorGetBatchScrapeErrorsValue)) onBatchScrapeErrors500ErrorGetBatchScrapeErrors(
            batchScrapeErrors500ErrorGetBatchScrapeErrorsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetBatchScrapeErrorsError)} holds no value.");
    }

    private static Task<GetBatchScrapeErrorsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<BatchScrapeErrors402ErrorGetBatchScrapeErrors>().As(
                AsBatchScrapeErrors402ErrorGetBatchScrapeErrors),
            429 => response.Json<BatchScrapeErrors429ErrorGetBatchScrapeErrors>().As(
                AsBatchScrapeErrors429ErrorGetBatchScrapeErrors),
            500 => response.Json<BatchScrapeErrors500ErrorGetBatchScrapeErrors>().As(
                AsBatchScrapeErrors500ErrorGetBatchScrapeErrors),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetBatchScrapeErrorsError> Response { get; } = new(Create);
}
