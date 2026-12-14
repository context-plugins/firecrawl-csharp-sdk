using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetScrapeStatusError : ApiError
{
    private readonly Optional<Scrape402ErrorGetScrapeStatusModel> _scrape402ErrorGetScrapeStatusModelValue;

    private readonly Optional<Scrape429ErrorGetScrapeStatusModel> _scrape429ErrorGetScrapeStatusModelValue;

    private readonly Optional<Scrape500ErrorGetScrapeStatusModel> _scrape500ErrorGetScrapeStatusModelValue;

    private GetScrapeStatusError(Optional<Scrape402ErrorGetScrapeStatusModel> scrape402ErrorGetScrapeStatusModelValue,
        Optional<Scrape429ErrorGetScrapeStatusModel> scrape429ErrorGetScrapeStatusModelValue,
        Optional<Scrape500ErrorGetScrapeStatusModel> scrape500ErrorGetScrapeStatusModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _scrape402ErrorGetScrapeStatusModelValue = scrape402ErrorGetScrapeStatusModelValue;
        _scrape429ErrorGetScrapeStatusModelValue = scrape429ErrorGetScrapeStatusModelValue;
        _scrape500ErrorGetScrapeStatusModelValue = scrape500ErrorGetScrapeStatusModelValue;
    }

    private static GetScrapeStatusError AsScrape402ErrorGetScrapeStatusModel(Scrape402ErrorGetScrapeStatusModel value) =>
        new(Optional<Scrape402ErrorGetScrapeStatusModel>.Some(value), default, default, default);

    private static GetScrapeStatusError AsScrape429ErrorGetScrapeStatusModel(Scrape429ErrorGetScrapeStatusModel value) =>
        new(default, Optional<Scrape429ErrorGetScrapeStatusModel>.Some(value), default, default);

    private static GetScrapeStatusError AsScrape500ErrorGetScrapeStatusModel(Scrape500ErrorGetScrapeStatusModel value) =>
        new(default, default, Optional<Scrape500ErrorGetScrapeStatusModel>.Some(value), default);

    private static GetScrapeStatusError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetScrape402ErrorGetScrapeStatusModel([NotNullWhen(true)] out Scrape402ErrorGetScrapeStatusModel? value) =>
        _scrape402ErrorGetScrapeStatusModelValue.TryGetValue(out value);

    public bool TryGetScrape429ErrorGetScrapeStatusModel([NotNullWhen(true)] out Scrape429ErrorGetScrapeStatusModel? value) =>
        _scrape429ErrorGetScrapeStatusModelValue.TryGetValue(out value);

    public bool TryGetScrape500ErrorGetScrapeStatusModel([NotNullWhen(true)] out Scrape500ErrorGetScrapeStatusModel? value) =>
        _scrape500ErrorGetScrapeStatusModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Scrape402ErrorGetScrapeStatusModel, TResult> onScrape402ErrorGetScrapeStatusModel,
        Func<Scrape429ErrorGetScrapeStatusModel, TResult> onScrape429ErrorGetScrapeStatusModel,
        Func<Scrape500ErrorGetScrapeStatusModel, TResult> onScrape500ErrorGetScrapeStatusModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetScrape402ErrorGetScrapeStatusModel(
                out var scrape402ErrorGetScrapeStatusModelValue) => onScrape402ErrorGetScrapeStatusModel(
                scrape402ErrorGetScrapeStatusModelValue),
            _ when TryGetScrape429ErrorGetScrapeStatusModel(
                out var scrape429ErrorGetScrapeStatusModelValue) => onScrape429ErrorGetScrapeStatusModel(
                scrape429ErrorGetScrapeStatusModelValue),
            _ when TryGetScrape500ErrorGetScrapeStatusModel(
                out var scrape500ErrorGetScrapeStatusModelValue) => onScrape500ErrorGetScrapeStatusModel(
                scrape500ErrorGetScrapeStatusModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetScrapeStatusError)} holds no value.")
        };

    public void Match(Action<Scrape402ErrorGetScrapeStatusModel> onScrape402ErrorGetScrapeStatusModel,
        Action<Scrape429ErrorGetScrapeStatusModel> onScrape429ErrorGetScrapeStatusModel,
        Action<Scrape500ErrorGetScrapeStatusModel> onScrape500ErrorGetScrapeStatusModel,
        Action<RawError> otherwise)
    {
        if (TryGetScrape402ErrorGetScrapeStatusModel(
            out var scrape402ErrorGetScrapeStatusModelValue)) onScrape402ErrorGetScrapeStatusModel(
            scrape402ErrorGetScrapeStatusModelValue);
        else if (TryGetScrape429ErrorGetScrapeStatusModel(
            out var scrape429ErrorGetScrapeStatusModelValue)) onScrape429ErrorGetScrapeStatusModel(
            scrape429ErrorGetScrapeStatusModelValue);
        else if (TryGetScrape500ErrorGetScrapeStatusModel(
            out var scrape500ErrorGetScrapeStatusModelValue)) onScrape500ErrorGetScrapeStatusModel(
            scrape500ErrorGetScrapeStatusModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetScrapeStatusError)} holds no value.");
    }

    private static Task<GetScrapeStatusError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Scrape402ErrorGetScrapeStatusModel>().As(AsScrape402ErrorGetScrapeStatusModel),
            429 => response.Json<Scrape429ErrorGetScrapeStatusModel>().As(AsScrape429ErrorGetScrapeStatusModel),
            500 => response.Json<Scrape500ErrorGetScrapeStatusModel>().As(AsScrape500ErrorGetScrapeStatusModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetScrapeStatusError> Response { get; } = new(Create);
}
