using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class CancelCrawlError : ApiError
{
    private readonly Optional<Crawl404ErrorCancelCrawl> _crawl404ErrorCancelCrawlValue;

    private readonly Optional<Crawl500ErrorModel> _crawl500ErrorModelValue;

    private CancelCrawlError(Optional<Crawl404ErrorCancelCrawl> crawl404ErrorCancelCrawlValue,
        Optional<Crawl500ErrorModel> crawl500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _crawl404ErrorCancelCrawlValue = crawl404ErrorCancelCrawlValue;
        _crawl500ErrorModelValue = crawl500ErrorModelValue;
    }

    private static CancelCrawlError AsCrawl404ErrorCancelCrawl(Crawl404ErrorCancelCrawl value) =>
        new(Optional<Crawl404ErrorCancelCrawl>.Some(value), default, default);

    private static CancelCrawlError AsCrawl500ErrorModel(Crawl500ErrorModel value) =>
        new(default, Optional<Crawl500ErrorModel>.Some(value), default);

    private static CancelCrawlError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetCrawl404ErrorCancelCrawl([NotNullWhen(true)] out Crawl404ErrorCancelCrawl? value) =>
        _crawl404ErrorCancelCrawlValue.TryGetValue(out value);

    public bool TryGetCrawl500ErrorModel([NotNullWhen(true)] out Crawl500ErrorModel? value) =>
        _crawl500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Crawl404ErrorCancelCrawl, TResult> onCrawl404ErrorCancelCrawl,
        Func<Crawl500ErrorModel, TResult> onCrawl500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCrawl404ErrorCancelCrawl(out var crawl404ErrorCancelCrawlValue) => onCrawl404ErrorCancelCrawl(
                crawl404ErrorCancelCrawlValue),
            _ when TryGetCrawl500ErrorModel(out var crawl500ErrorModelValue) => onCrawl500ErrorModel(
                crawl500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CancelCrawlError)} holds no value.")
        };

    public void Match(Action<Crawl404ErrorCancelCrawl> onCrawl404ErrorCancelCrawl,
        Action<Crawl500ErrorModel> onCrawl500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetCrawl404ErrorCancelCrawl(out var crawl404ErrorCancelCrawlValue)) onCrawl404ErrorCancelCrawl(
            crawl404ErrorCancelCrawlValue);
        else if (TryGetCrawl500ErrorModel(out var crawl500ErrorModelValue)) onCrawl500ErrorModel(
            crawl500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CancelCrawlError)} holds no value.");
    }

    private static Task<CancelCrawlError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Crawl404ErrorCancelCrawl>().As(AsCrawl404ErrorCancelCrawl),
            500 => response.Json<Crawl500ErrorModel>().As(AsCrawl500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CancelCrawlError> Response { get; } = new(Create);
}
