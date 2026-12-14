using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class CrawlParamsPreviewError : ApiError
{
    private readonly Optional<CrawlParamsPreview400ErrorCrawlParamsPreview> _crawlParamsPreview400ErrorCrawlParamsPreviewValue;

    private readonly Optional<CrawlParamsPreview401ErrorCrawlParamsPreview> _crawlParamsPreview401ErrorCrawlParamsPreviewValue;

    private readonly Optional<CrawlParamsPreview500ErrorCrawlParamsPreview> _crawlParamsPreview500ErrorCrawlParamsPreviewValue;

    private CrawlParamsPreviewError(Optional<CrawlParamsPreview400ErrorCrawlParamsPreview> crawlParamsPreview400ErrorCrawlParamsPreviewValue,
        Optional<CrawlParamsPreview401ErrorCrawlParamsPreview> crawlParamsPreview401ErrorCrawlParamsPreviewValue,
        Optional<CrawlParamsPreview500ErrorCrawlParamsPreview> crawlParamsPreview500ErrorCrawlParamsPreviewValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _crawlParamsPreview400ErrorCrawlParamsPreviewValue = crawlParamsPreview400ErrorCrawlParamsPreviewValue;
        _crawlParamsPreview401ErrorCrawlParamsPreviewValue = crawlParamsPreview401ErrorCrawlParamsPreviewValue;
        _crawlParamsPreview500ErrorCrawlParamsPreviewValue = crawlParamsPreview500ErrorCrawlParamsPreviewValue;
    }

    private static CrawlParamsPreviewError AsCrawlParamsPreview400ErrorCrawlParamsPreview(CrawlParamsPreview400ErrorCrawlParamsPreview value) =>
        new(Optional<CrawlParamsPreview400ErrorCrawlParamsPreview>.Some(value), default, default, default);

    private static CrawlParamsPreviewError AsCrawlParamsPreview401ErrorCrawlParamsPreview(CrawlParamsPreview401ErrorCrawlParamsPreview value) =>
        new(default, Optional<CrawlParamsPreview401ErrorCrawlParamsPreview>.Some(value), default, default);

    private static CrawlParamsPreviewError AsCrawlParamsPreview500ErrorCrawlParamsPreview(CrawlParamsPreview500ErrorCrawlParamsPreview value) =>
        new(default, default, Optional<CrawlParamsPreview500ErrorCrawlParamsPreview>.Some(value), default);

    private static CrawlParamsPreviewError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCrawlParamsPreview400ErrorCrawlParamsPreview([NotNullWhen(true)] out CrawlParamsPreview400ErrorCrawlParamsPreview? value) =>
        _crawlParamsPreview400ErrorCrawlParamsPreviewValue.TryGetValue(out value);

    public bool TryGetCrawlParamsPreview401ErrorCrawlParamsPreview([NotNullWhen(true)] out CrawlParamsPreview401ErrorCrawlParamsPreview? value) =>
        _crawlParamsPreview401ErrorCrawlParamsPreviewValue.TryGetValue(out value);

    public bool TryGetCrawlParamsPreview500ErrorCrawlParamsPreview([NotNullWhen(true)] out CrawlParamsPreview500ErrorCrawlParamsPreview? value) =>
        _crawlParamsPreview500ErrorCrawlParamsPreviewValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CrawlParamsPreview400ErrorCrawlParamsPreview, TResult> onCrawlParamsPreview400ErrorCrawlParamsPreview,
        Func<CrawlParamsPreview401ErrorCrawlParamsPreview, TResult> onCrawlParamsPreview401ErrorCrawlParamsPreview,
        Func<CrawlParamsPreview500ErrorCrawlParamsPreview, TResult> onCrawlParamsPreview500ErrorCrawlParamsPreview,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCrawlParamsPreview400ErrorCrawlParamsPreview(
                out var crawlParamsPreview400ErrorCrawlParamsPreviewValue) => onCrawlParamsPreview400ErrorCrawlParamsPreview(
                crawlParamsPreview400ErrorCrawlParamsPreviewValue),
            _ when TryGetCrawlParamsPreview401ErrorCrawlParamsPreview(
                out var crawlParamsPreview401ErrorCrawlParamsPreviewValue) => onCrawlParamsPreview401ErrorCrawlParamsPreview(
                crawlParamsPreview401ErrorCrawlParamsPreviewValue),
            _ when TryGetCrawlParamsPreview500ErrorCrawlParamsPreview(
                out var crawlParamsPreview500ErrorCrawlParamsPreviewValue) => onCrawlParamsPreview500ErrorCrawlParamsPreview(
                crawlParamsPreview500ErrorCrawlParamsPreviewValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CrawlParamsPreviewError)} holds no value.")
        };

    public void Match(Action<CrawlParamsPreview400ErrorCrawlParamsPreview> onCrawlParamsPreview400ErrorCrawlParamsPreview,
        Action<CrawlParamsPreview401ErrorCrawlParamsPreview> onCrawlParamsPreview401ErrorCrawlParamsPreview,
        Action<CrawlParamsPreview500ErrorCrawlParamsPreview> onCrawlParamsPreview500ErrorCrawlParamsPreview,
        Action<RawError> otherwise)
    {
        if (TryGetCrawlParamsPreview400ErrorCrawlParamsPreview(
            out var crawlParamsPreview400ErrorCrawlParamsPreviewValue)) onCrawlParamsPreview400ErrorCrawlParamsPreview(
            crawlParamsPreview400ErrorCrawlParamsPreviewValue);
        else if (TryGetCrawlParamsPreview401ErrorCrawlParamsPreview(
            out var crawlParamsPreview401ErrorCrawlParamsPreviewValue)) onCrawlParamsPreview401ErrorCrawlParamsPreview(
            crawlParamsPreview401ErrorCrawlParamsPreviewValue);
        else if (TryGetCrawlParamsPreview500ErrorCrawlParamsPreview(
            out var crawlParamsPreview500ErrorCrawlParamsPreviewValue)) onCrawlParamsPreview500ErrorCrawlParamsPreview(
            crawlParamsPreview500ErrorCrawlParamsPreviewValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CrawlParamsPreviewError)} holds no value.");
    }

    private static Task<CrawlParamsPreviewError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CrawlParamsPreview400ErrorCrawlParamsPreview>().As(
                AsCrawlParamsPreview400ErrorCrawlParamsPreview),
            401 => response.Json<CrawlParamsPreview401ErrorCrawlParamsPreview>().As(
                AsCrawlParamsPreview401ErrorCrawlParamsPreview),
            500 => response.Json<CrawlParamsPreview500ErrorCrawlParamsPreview>().As(
                AsCrawlParamsPreview500ErrorCrawlParamsPreview),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CrawlParamsPreviewError> Response { get; } = new(Create);
}
