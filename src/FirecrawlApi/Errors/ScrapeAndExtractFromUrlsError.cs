using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class ScrapeAndExtractFromUrlsError : ApiError
{
    private readonly Optional<BatchScrape402ErrorModel> _batchScrape402ErrorModelValue;

    private readonly Optional<BatchScrape429ErrorModel> _batchScrape429ErrorModelValue;

    private readonly Optional<BatchScrape500ErrorModel> _batchScrape500ErrorModelValue;

    private ScrapeAndExtractFromUrlsError(Optional<BatchScrape402ErrorModel> batchScrape402ErrorModelValue,
        Optional<BatchScrape429ErrorModel> batchScrape429ErrorModelValue,
        Optional<BatchScrape500ErrorModel> batchScrape500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _batchScrape402ErrorModelValue = batchScrape402ErrorModelValue;
        _batchScrape429ErrorModelValue = batchScrape429ErrorModelValue;
        _batchScrape500ErrorModelValue = batchScrape500ErrorModelValue;
    }

    private static ScrapeAndExtractFromUrlsError AsBatchScrape402ErrorModel(BatchScrape402ErrorModel value) =>
        new(Optional<BatchScrape402ErrorModel>.Some(value), default, default, default);

    private static ScrapeAndExtractFromUrlsError AsBatchScrape429ErrorModel(BatchScrape429ErrorModel value) =>
        new(default, Optional<BatchScrape429ErrorModel>.Some(value), default, default);

    private static ScrapeAndExtractFromUrlsError AsBatchScrape500ErrorModel(BatchScrape500ErrorModel value) =>
        new(default, default, Optional<BatchScrape500ErrorModel>.Some(value), default);

    private static ScrapeAndExtractFromUrlsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBatchScrape402ErrorModel([NotNullWhen(true)] out BatchScrape402ErrorModel? value) =>
        _batchScrape402ErrorModelValue.TryGetValue(out value);

    public bool TryGetBatchScrape429ErrorModel([NotNullWhen(true)] out BatchScrape429ErrorModel? value) =>
        _batchScrape429ErrorModelValue.TryGetValue(out value);

    public bool TryGetBatchScrape500ErrorModel([NotNullWhen(true)] out BatchScrape500ErrorModel? value) =>
        _batchScrape500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BatchScrape402ErrorModel, TResult> onBatchScrape402ErrorModel,
        Func<BatchScrape429ErrorModel, TResult> onBatchScrape429ErrorModel,
        Func<BatchScrape500ErrorModel, TResult> onBatchScrape500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBatchScrape402ErrorModel(out var batchScrape402ErrorModelValue) => onBatchScrape402ErrorModel(
                batchScrape402ErrorModelValue),
            _ when TryGetBatchScrape429ErrorModel(out var batchScrape429ErrorModelValue) => onBatchScrape429ErrorModel(
                batchScrape429ErrorModelValue),
            _ when TryGetBatchScrape500ErrorModel(out var batchScrape500ErrorModelValue) => onBatchScrape500ErrorModel(
                batchScrape500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ScrapeAndExtractFromUrlsError)} holds no value.")
        };

    public void Match(Action<BatchScrape402ErrorModel> onBatchScrape402ErrorModel,
        Action<BatchScrape429ErrorModel> onBatchScrape429ErrorModel,
        Action<BatchScrape500ErrorModel> onBatchScrape500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetBatchScrape402ErrorModel(out var batchScrape402ErrorModelValue)) onBatchScrape402ErrorModel(
            batchScrape402ErrorModelValue);
        else if (TryGetBatchScrape429ErrorModel(out var batchScrape429ErrorModelValue)) onBatchScrape429ErrorModel(
            batchScrape429ErrorModelValue);
        else if (TryGetBatchScrape500ErrorModel(out var batchScrape500ErrorModelValue)) onBatchScrape500ErrorModel(
            batchScrape500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ScrapeAndExtractFromUrlsError)} holds no value.");
    }

    private static Task<ScrapeAndExtractFromUrlsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<BatchScrape402ErrorModel>().As(AsBatchScrape402ErrorModel),
            429 => response.Json<BatchScrape429ErrorModel>().As(AsBatchScrape429ErrorModel),
            500 => response.Json<BatchScrape500ErrorModel>().As(AsBatchScrape500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ScrapeAndExtractFromUrlsError> Response { get; } = new(Create);
}
