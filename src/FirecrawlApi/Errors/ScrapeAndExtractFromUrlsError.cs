using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class ScrapeAndExtractFromUrlsError : ApiError
{
    private readonly Optional<BatchScrape402Error1> _batchScrape402Error1Value;

    private readonly Optional<BatchScrape429Error1> _batchScrape429Error1Value;

    private readonly Optional<BatchScrape500Error1> _batchScrape500Error1Value;

    private ScrapeAndExtractFromUrlsError(Optional<BatchScrape402Error1> batchScrape402Error1Value,
        Optional<BatchScrape429Error1> batchScrape429Error1Value,
        Optional<BatchScrape500Error1> batchScrape500Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _batchScrape402Error1Value = batchScrape402Error1Value;
        _batchScrape429Error1Value = batchScrape429Error1Value;
        _batchScrape500Error1Value = batchScrape500Error1Value;
    }

    private static ScrapeAndExtractFromUrlsError AsBatchScrape402Error1(BatchScrape402Error1 value) =>
        new(Optional<BatchScrape402Error1>.Some(value), default, default, default);

    private static ScrapeAndExtractFromUrlsError AsBatchScrape429Error1(BatchScrape429Error1 value) =>
        new(default, Optional<BatchScrape429Error1>.Some(value), default, default);

    private static ScrapeAndExtractFromUrlsError AsBatchScrape500Error1(BatchScrape500Error1 value) =>
        new(default, default, Optional<BatchScrape500Error1>.Some(value), default);

    private static ScrapeAndExtractFromUrlsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBatchScrape402Error1(out BatchScrape402Error1 value) =>
        _batchScrape402Error1Value.TryGetValue(out value);

    public bool TryGetBatchScrape429Error1(out BatchScrape429Error1 value) =>
        _batchScrape429Error1Value.TryGetValue(out value);

    public bool TryGetBatchScrape500Error1(out BatchScrape500Error1 value) =>
        _batchScrape500Error1Value.TryGetValue(out value);

    private static Task<ScrapeAndExtractFromUrlsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<BatchScrape402Error1>().As(AsBatchScrape402Error1),
            429 => response.Json<BatchScrape429Error1>().As(AsBatchScrape429Error1),
            500 => response.Json<BatchScrape500Error1>().As(AsBatchScrape500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ScrapeAndExtractFromUrlsError> Response { get; } = new(Create);
}
