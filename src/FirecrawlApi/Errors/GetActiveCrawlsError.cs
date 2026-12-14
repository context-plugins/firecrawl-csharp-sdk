using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetActiveCrawlsError : ApiError
{
    private readonly Optional<CrawlActive402ErrorGetActiveCrawls> _crawlActive402ErrorGetActiveCrawlsValue;

    private readonly Optional<CrawlActive429ErrorGetActiveCrawls> _crawlActive429ErrorGetActiveCrawlsValue;

    private readonly Optional<CrawlActive500ErrorGetActiveCrawls> _crawlActive500ErrorGetActiveCrawlsValue;

    private GetActiveCrawlsError(Optional<CrawlActive402ErrorGetActiveCrawls> crawlActive402ErrorGetActiveCrawlsValue,
        Optional<CrawlActive429ErrorGetActiveCrawls> crawlActive429ErrorGetActiveCrawlsValue,
        Optional<CrawlActive500ErrorGetActiveCrawls> crawlActive500ErrorGetActiveCrawlsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _crawlActive402ErrorGetActiveCrawlsValue = crawlActive402ErrorGetActiveCrawlsValue;
        _crawlActive429ErrorGetActiveCrawlsValue = crawlActive429ErrorGetActiveCrawlsValue;
        _crawlActive500ErrorGetActiveCrawlsValue = crawlActive500ErrorGetActiveCrawlsValue;
    }

    private static GetActiveCrawlsError AsCrawlActive402ErrorGetActiveCrawls(CrawlActive402ErrorGetActiveCrawls value) =>
        new(Optional<CrawlActive402ErrorGetActiveCrawls>.Some(value), default, default, default);

    private static GetActiveCrawlsError AsCrawlActive429ErrorGetActiveCrawls(CrawlActive429ErrorGetActiveCrawls value) =>
        new(default, Optional<CrawlActive429ErrorGetActiveCrawls>.Some(value), default, default);

    private static GetActiveCrawlsError AsCrawlActive500ErrorGetActiveCrawls(CrawlActive500ErrorGetActiveCrawls value) =>
        new(default, default, Optional<CrawlActive500ErrorGetActiveCrawls>.Some(value), default);

    private static GetActiveCrawlsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCrawlActive402ErrorGetActiveCrawls([NotNullWhen(true)] out CrawlActive402ErrorGetActiveCrawls? value) =>
        _crawlActive402ErrorGetActiveCrawlsValue.TryGetValue(out value);

    public bool TryGetCrawlActive429ErrorGetActiveCrawls([NotNullWhen(true)] out CrawlActive429ErrorGetActiveCrawls? value) =>
        _crawlActive429ErrorGetActiveCrawlsValue.TryGetValue(out value);

    public bool TryGetCrawlActive500ErrorGetActiveCrawls([NotNullWhen(true)] out CrawlActive500ErrorGetActiveCrawls? value) =>
        _crawlActive500ErrorGetActiveCrawlsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CrawlActive402ErrorGetActiveCrawls, TResult> onCrawlActive402ErrorGetActiveCrawls,
        Func<CrawlActive429ErrorGetActiveCrawls, TResult> onCrawlActive429ErrorGetActiveCrawls,
        Func<CrawlActive500ErrorGetActiveCrawls, TResult> onCrawlActive500ErrorGetActiveCrawls,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCrawlActive402ErrorGetActiveCrawls(
                out var crawlActive402ErrorGetActiveCrawlsValue) => onCrawlActive402ErrorGetActiveCrawls(
                crawlActive402ErrorGetActiveCrawlsValue),
            _ when TryGetCrawlActive429ErrorGetActiveCrawls(
                out var crawlActive429ErrorGetActiveCrawlsValue) => onCrawlActive429ErrorGetActiveCrawls(
                crawlActive429ErrorGetActiveCrawlsValue),
            _ when TryGetCrawlActive500ErrorGetActiveCrawls(
                out var crawlActive500ErrorGetActiveCrawlsValue) => onCrawlActive500ErrorGetActiveCrawls(
                crawlActive500ErrorGetActiveCrawlsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetActiveCrawlsError)} holds no value.")
        };

    public void Match(Action<CrawlActive402ErrorGetActiveCrawls> onCrawlActive402ErrorGetActiveCrawls,
        Action<CrawlActive429ErrorGetActiveCrawls> onCrawlActive429ErrorGetActiveCrawls,
        Action<CrawlActive500ErrorGetActiveCrawls> onCrawlActive500ErrorGetActiveCrawls,
        Action<RawError> otherwise)
    {
        if (TryGetCrawlActive402ErrorGetActiveCrawls(
            out var crawlActive402ErrorGetActiveCrawlsValue)) onCrawlActive402ErrorGetActiveCrawls(
            crawlActive402ErrorGetActiveCrawlsValue);
        else if (TryGetCrawlActive429ErrorGetActiveCrawls(
            out var crawlActive429ErrorGetActiveCrawlsValue)) onCrawlActive429ErrorGetActiveCrawls(
            crawlActive429ErrorGetActiveCrawlsValue);
        else if (TryGetCrawlActive500ErrorGetActiveCrawls(
            out var crawlActive500ErrorGetActiveCrawlsValue)) onCrawlActive500ErrorGetActiveCrawls(
            crawlActive500ErrorGetActiveCrawlsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetActiveCrawlsError)} holds no value.");
    }

    private static Task<GetActiveCrawlsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<CrawlActive402ErrorGetActiveCrawls>().As(AsCrawlActive402ErrorGetActiveCrawls),
            429 => response.Json<CrawlActive429ErrorGetActiveCrawls>().As(AsCrawlActive429ErrorGetActiveCrawls),
            500 => response.Json<CrawlActive500ErrorGetActiveCrawls>().As(AsCrawlActive500ErrorGetActiveCrawls),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetActiveCrawlsError> Response { get; } = new(Create);
}
