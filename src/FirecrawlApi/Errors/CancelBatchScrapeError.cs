using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class CancelBatchScrapeError : ApiError
{
    private readonly Optional<BatchScrape404ErrorCancelBatchScrape> _batchScrape404ErrorCancelBatchScrapeValue;

    private readonly Optional<BatchScrape500ErrorModel> _batchScrape500ErrorModelValue;

    private CancelBatchScrapeError(Optional<BatchScrape404ErrorCancelBatchScrape> batchScrape404ErrorCancelBatchScrapeValue,
        Optional<BatchScrape500ErrorModel> batchScrape500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _batchScrape404ErrorCancelBatchScrapeValue = batchScrape404ErrorCancelBatchScrapeValue;
        _batchScrape500ErrorModelValue = batchScrape500ErrorModelValue;
    }

    private static CancelBatchScrapeError AsBatchScrape404ErrorCancelBatchScrape(BatchScrape404ErrorCancelBatchScrape value) =>
        new(Optional<BatchScrape404ErrorCancelBatchScrape>.Some(value), default, default);

    private static CancelBatchScrapeError AsBatchScrape500ErrorModel(BatchScrape500ErrorModel value) =>
        new(default, Optional<BatchScrape500ErrorModel>.Some(value), default);

    private static CancelBatchScrapeError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBatchScrape404ErrorCancelBatchScrape([NotNullWhen(true)] out BatchScrape404ErrorCancelBatchScrape? value) =>
        _batchScrape404ErrorCancelBatchScrapeValue.TryGetValue(out value);

    public bool TryGetBatchScrape500ErrorModel([NotNullWhen(true)] out BatchScrape500ErrorModel? value) =>
        _batchScrape500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BatchScrape404ErrorCancelBatchScrape, TResult> onBatchScrape404ErrorCancelBatchScrape,
        Func<BatchScrape500ErrorModel, TResult> onBatchScrape500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBatchScrape404ErrorCancelBatchScrape(
                out var batchScrape404ErrorCancelBatchScrapeValue) => onBatchScrape404ErrorCancelBatchScrape(
                batchScrape404ErrorCancelBatchScrapeValue),
            _ when TryGetBatchScrape500ErrorModel(out var batchScrape500ErrorModelValue) => onBatchScrape500ErrorModel(
                batchScrape500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CancelBatchScrapeError)} holds no value.")
        };

    public void Match(Action<BatchScrape404ErrorCancelBatchScrape> onBatchScrape404ErrorCancelBatchScrape,
        Action<BatchScrape500ErrorModel> onBatchScrape500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetBatchScrape404ErrorCancelBatchScrape(
            out var batchScrape404ErrorCancelBatchScrapeValue)) onBatchScrape404ErrorCancelBatchScrape(
            batchScrape404ErrorCancelBatchScrapeValue);
        else if (TryGetBatchScrape500ErrorModel(out var batchScrape500ErrorModelValue)) onBatchScrape500ErrorModel(
            batchScrape500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CancelBatchScrapeError)} holds no value.");
    }

    private static Task<CancelBatchScrapeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<BatchScrape404ErrorCancelBatchScrape>().As(AsBatchScrape404ErrorCancelBatchScrape),
            500 => response.Json<BatchScrape500ErrorModel>().As(AsBatchScrape500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CancelBatchScrapeError> Response { get; } = new(Create);
}
