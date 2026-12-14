using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class ScrapeAndExtractFromUrlError : ApiError
{
    private readonly Optional<Scrape402ErrorScrapeAndExtractFromUrl> _scrape402ErrorScrapeAndExtractFromUrlValue;

    private readonly Optional<Scrape429ErrorScrapeAndExtractFromUrl> _scrape429ErrorScrapeAndExtractFromUrlValue;

    private readonly Optional<Scrape500ErrorScrapeAndExtractFromUrl> _scrape500ErrorScrapeAndExtractFromUrlValue;

    private ScrapeAndExtractFromUrlError(Optional<Scrape402ErrorScrapeAndExtractFromUrl> scrape402ErrorScrapeAndExtractFromUrlValue,
        Optional<Scrape429ErrorScrapeAndExtractFromUrl> scrape429ErrorScrapeAndExtractFromUrlValue,
        Optional<Scrape500ErrorScrapeAndExtractFromUrl> scrape500ErrorScrapeAndExtractFromUrlValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _scrape402ErrorScrapeAndExtractFromUrlValue = scrape402ErrorScrapeAndExtractFromUrlValue;
        _scrape429ErrorScrapeAndExtractFromUrlValue = scrape429ErrorScrapeAndExtractFromUrlValue;
        _scrape500ErrorScrapeAndExtractFromUrlValue = scrape500ErrorScrapeAndExtractFromUrlValue;
    }

    private static ScrapeAndExtractFromUrlError AsScrape402ErrorScrapeAndExtractFromUrl(Scrape402ErrorScrapeAndExtractFromUrl value) =>
        new(Optional<Scrape402ErrorScrapeAndExtractFromUrl>.Some(value), default, default, default);

    private static ScrapeAndExtractFromUrlError AsScrape429ErrorScrapeAndExtractFromUrl(Scrape429ErrorScrapeAndExtractFromUrl value) =>
        new(default, Optional<Scrape429ErrorScrapeAndExtractFromUrl>.Some(value), default, default);

    private static ScrapeAndExtractFromUrlError AsScrape500ErrorScrapeAndExtractFromUrl(Scrape500ErrorScrapeAndExtractFromUrl value) =>
        new(default, default, Optional<Scrape500ErrorScrapeAndExtractFromUrl>.Some(value), default);

    private static ScrapeAndExtractFromUrlError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetScrape402ErrorScrapeAndExtractFromUrl([NotNullWhen(true)] out Scrape402ErrorScrapeAndExtractFromUrl? value) =>
        _scrape402ErrorScrapeAndExtractFromUrlValue.TryGetValue(out value);

    public bool TryGetScrape429ErrorScrapeAndExtractFromUrl([NotNullWhen(true)] out Scrape429ErrorScrapeAndExtractFromUrl? value) =>
        _scrape429ErrorScrapeAndExtractFromUrlValue.TryGetValue(out value);

    public bool TryGetScrape500ErrorScrapeAndExtractFromUrl([NotNullWhen(true)] out Scrape500ErrorScrapeAndExtractFromUrl? value) =>
        _scrape500ErrorScrapeAndExtractFromUrlValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Scrape402ErrorScrapeAndExtractFromUrl, TResult> onScrape402ErrorScrapeAndExtractFromUrl,
        Func<Scrape429ErrorScrapeAndExtractFromUrl, TResult> onScrape429ErrorScrapeAndExtractFromUrl,
        Func<Scrape500ErrorScrapeAndExtractFromUrl, TResult> onScrape500ErrorScrapeAndExtractFromUrl,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetScrape402ErrorScrapeAndExtractFromUrl(
                out var scrape402ErrorScrapeAndExtractFromUrlValue) => onScrape402ErrorScrapeAndExtractFromUrl(
                scrape402ErrorScrapeAndExtractFromUrlValue),
            _ when TryGetScrape429ErrorScrapeAndExtractFromUrl(
                out var scrape429ErrorScrapeAndExtractFromUrlValue) => onScrape429ErrorScrapeAndExtractFromUrl(
                scrape429ErrorScrapeAndExtractFromUrlValue),
            _ when TryGetScrape500ErrorScrapeAndExtractFromUrl(
                out var scrape500ErrorScrapeAndExtractFromUrlValue) => onScrape500ErrorScrapeAndExtractFromUrl(
                scrape500ErrorScrapeAndExtractFromUrlValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ScrapeAndExtractFromUrlError)} holds no value.")
        };

    public void Match(Action<Scrape402ErrorScrapeAndExtractFromUrl> onScrape402ErrorScrapeAndExtractFromUrl,
        Action<Scrape429ErrorScrapeAndExtractFromUrl> onScrape429ErrorScrapeAndExtractFromUrl,
        Action<Scrape500ErrorScrapeAndExtractFromUrl> onScrape500ErrorScrapeAndExtractFromUrl,
        Action<RawError> otherwise)
    {
        if (TryGetScrape402ErrorScrapeAndExtractFromUrl(
            out var scrape402ErrorScrapeAndExtractFromUrlValue)) onScrape402ErrorScrapeAndExtractFromUrl(
            scrape402ErrorScrapeAndExtractFromUrlValue);
        else if (TryGetScrape429ErrorScrapeAndExtractFromUrl(
            out var scrape429ErrorScrapeAndExtractFromUrlValue)) onScrape429ErrorScrapeAndExtractFromUrl(
            scrape429ErrorScrapeAndExtractFromUrlValue);
        else if (TryGetScrape500ErrorScrapeAndExtractFromUrl(
            out var scrape500ErrorScrapeAndExtractFromUrlValue)) onScrape500ErrorScrapeAndExtractFromUrl(
            scrape500ErrorScrapeAndExtractFromUrlValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ScrapeAndExtractFromUrlError)} holds no value.");
    }

    private static Task<ScrapeAndExtractFromUrlError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Scrape402ErrorScrapeAndExtractFromUrl>().As(AsScrape402ErrorScrapeAndExtractFromUrl),
            429 => response.Json<Scrape429ErrorScrapeAndExtractFromUrl>().As(AsScrape429ErrorScrapeAndExtractFromUrl),
            500 => response.Json<Scrape500ErrorScrapeAndExtractFromUrl>().As(AsScrape500ErrorScrapeAndExtractFromUrl),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ScrapeAndExtractFromUrlError> Response { get; } = new(Create);
}
