using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetCrawlErrorsError : ApiError
{
    private readonly Optional<CrawlErrors402ErrorGetCrawlErrors> _crawlErrors402ErrorGetCrawlErrorsValue;

    private readonly Optional<CrawlErrors429ErrorGetCrawlErrors> _crawlErrors429ErrorGetCrawlErrorsValue;

    private readonly Optional<CrawlErrors500ErrorGetCrawlErrors> _crawlErrors500ErrorGetCrawlErrorsValue;

    private GetCrawlErrorsError(Optional<CrawlErrors402ErrorGetCrawlErrors> crawlErrors402ErrorGetCrawlErrorsValue,
        Optional<CrawlErrors429ErrorGetCrawlErrors> crawlErrors429ErrorGetCrawlErrorsValue,
        Optional<CrawlErrors500ErrorGetCrawlErrors> crawlErrors500ErrorGetCrawlErrorsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _crawlErrors402ErrorGetCrawlErrorsValue = crawlErrors402ErrorGetCrawlErrorsValue;
        _crawlErrors429ErrorGetCrawlErrorsValue = crawlErrors429ErrorGetCrawlErrorsValue;
        _crawlErrors500ErrorGetCrawlErrorsValue = crawlErrors500ErrorGetCrawlErrorsValue;
    }

    private static GetCrawlErrorsError AsCrawlErrors402ErrorGetCrawlErrors(CrawlErrors402ErrorGetCrawlErrors value) =>
        new(Optional<CrawlErrors402ErrorGetCrawlErrors>.Some(value), default, default, default);

    private static GetCrawlErrorsError AsCrawlErrors429ErrorGetCrawlErrors(CrawlErrors429ErrorGetCrawlErrors value) =>
        new(default, Optional<CrawlErrors429ErrorGetCrawlErrors>.Some(value), default, default);

    private static GetCrawlErrorsError AsCrawlErrors500ErrorGetCrawlErrors(CrawlErrors500ErrorGetCrawlErrors value) =>
        new(default, default, Optional<CrawlErrors500ErrorGetCrawlErrors>.Some(value), default);

    private static GetCrawlErrorsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCrawlErrors402ErrorGetCrawlErrors([NotNullWhen(true)] out CrawlErrors402ErrorGetCrawlErrors? value) =>
        _crawlErrors402ErrorGetCrawlErrorsValue.TryGetValue(out value);

    public bool TryGetCrawlErrors429ErrorGetCrawlErrors([NotNullWhen(true)] out CrawlErrors429ErrorGetCrawlErrors? value) =>
        _crawlErrors429ErrorGetCrawlErrorsValue.TryGetValue(out value);

    public bool TryGetCrawlErrors500ErrorGetCrawlErrors([NotNullWhen(true)] out CrawlErrors500ErrorGetCrawlErrors? value) =>
        _crawlErrors500ErrorGetCrawlErrorsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CrawlErrors402ErrorGetCrawlErrors, TResult> onCrawlErrors402ErrorGetCrawlErrors,
        Func<CrawlErrors429ErrorGetCrawlErrors, TResult> onCrawlErrors429ErrorGetCrawlErrors,
        Func<CrawlErrors500ErrorGetCrawlErrors, TResult> onCrawlErrors500ErrorGetCrawlErrors,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCrawlErrors402ErrorGetCrawlErrors(
                out var crawlErrors402ErrorGetCrawlErrorsValue) => onCrawlErrors402ErrorGetCrawlErrors(
                crawlErrors402ErrorGetCrawlErrorsValue),
            _ when TryGetCrawlErrors429ErrorGetCrawlErrors(
                out var crawlErrors429ErrorGetCrawlErrorsValue) => onCrawlErrors429ErrorGetCrawlErrors(
                crawlErrors429ErrorGetCrawlErrorsValue),
            _ when TryGetCrawlErrors500ErrorGetCrawlErrors(
                out var crawlErrors500ErrorGetCrawlErrorsValue) => onCrawlErrors500ErrorGetCrawlErrors(
                crawlErrors500ErrorGetCrawlErrorsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCrawlErrorsError)} holds no value.")
        };

    public void Match(Action<CrawlErrors402ErrorGetCrawlErrors> onCrawlErrors402ErrorGetCrawlErrors,
        Action<CrawlErrors429ErrorGetCrawlErrors> onCrawlErrors429ErrorGetCrawlErrors,
        Action<CrawlErrors500ErrorGetCrawlErrors> onCrawlErrors500ErrorGetCrawlErrors,
        Action<RawError> otherwise)
    {
        if (TryGetCrawlErrors402ErrorGetCrawlErrors(
            out var crawlErrors402ErrorGetCrawlErrorsValue)) onCrawlErrors402ErrorGetCrawlErrors(
            crawlErrors402ErrorGetCrawlErrorsValue);
        else if (TryGetCrawlErrors429ErrorGetCrawlErrors(
            out var crawlErrors429ErrorGetCrawlErrorsValue)) onCrawlErrors429ErrorGetCrawlErrors(
            crawlErrors429ErrorGetCrawlErrorsValue);
        else if (TryGetCrawlErrors500ErrorGetCrawlErrors(
            out var crawlErrors500ErrorGetCrawlErrorsValue)) onCrawlErrors500ErrorGetCrawlErrors(
            crawlErrors500ErrorGetCrawlErrorsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCrawlErrorsError)} holds no value.");
    }

    private static Task<GetCrawlErrorsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<CrawlErrors402ErrorGetCrawlErrors>().As(AsCrawlErrors402ErrorGetCrawlErrors),
            429 => response.Json<CrawlErrors429ErrorGetCrawlErrors>().As(AsCrawlErrors429ErrorGetCrawlErrors),
            500 => response.Json<CrawlErrors500ErrorGetCrawlErrors>().As(AsCrawlErrors500ErrorGetCrawlErrors),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCrawlErrorsError> Response { get; } = new(Create);
}
