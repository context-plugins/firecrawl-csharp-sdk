using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class SearchAndScrapeError : ApiError
{
    private readonly Optional<Search408ErrorSearchAndScrape> _search408ErrorSearchAndScrapeValue;

    private readonly Optional<Search500ErrorSearchAndScrape> _search500ErrorSearchAndScrapeValue;

    private SearchAndScrapeError(Optional<Search408ErrorSearchAndScrape> search408ErrorSearchAndScrapeValue,
        Optional<Search500ErrorSearchAndScrape> search500ErrorSearchAndScrapeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _search408ErrorSearchAndScrapeValue = search408ErrorSearchAndScrapeValue;
        _search500ErrorSearchAndScrapeValue = search500ErrorSearchAndScrapeValue;
    }

    private static SearchAndScrapeError AsSearch408ErrorSearchAndScrape(Search408ErrorSearchAndScrape value) =>
        new(Optional<Search408ErrorSearchAndScrape>.Some(value), default, default);

    private static SearchAndScrapeError AsSearch500ErrorSearchAndScrape(Search500ErrorSearchAndScrape value) =>
        new(default, Optional<Search500ErrorSearchAndScrape>.Some(value), default);

    private static SearchAndScrapeError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetSearch408ErrorSearchAndScrape([NotNullWhen(true)] out Search408ErrorSearchAndScrape? value) =>
        _search408ErrorSearchAndScrapeValue.TryGetValue(out value);

    public bool TryGetSearch500ErrorSearchAndScrape([NotNullWhen(true)] out Search500ErrorSearchAndScrape? value) =>
        _search500ErrorSearchAndScrapeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Search408ErrorSearchAndScrape, TResult> onSearch408ErrorSearchAndScrape,
        Func<Search500ErrorSearchAndScrape, TResult> onSearch500ErrorSearchAndScrape,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSearch408ErrorSearchAndScrape(
                out var search408ErrorSearchAndScrapeValue) => onSearch408ErrorSearchAndScrape(
                search408ErrorSearchAndScrapeValue),
            _ when TryGetSearch500ErrorSearchAndScrape(
                out var search500ErrorSearchAndScrapeValue) => onSearch500ErrorSearchAndScrape(
                search500ErrorSearchAndScrapeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchAndScrapeError)} holds no value.")
        };

    public void Match(Action<Search408ErrorSearchAndScrape> onSearch408ErrorSearchAndScrape,
        Action<Search500ErrorSearchAndScrape> onSearch500ErrorSearchAndScrape,
        Action<RawError> otherwise)
    {
        if (TryGetSearch408ErrorSearchAndScrape(
            out var search408ErrorSearchAndScrapeValue)) onSearch408ErrorSearchAndScrape(
            search408ErrorSearchAndScrapeValue);
        else if (TryGetSearch500ErrorSearchAndScrape(
            out var search500ErrorSearchAndScrapeValue)) onSearch500ErrorSearchAndScrape(
            search500ErrorSearchAndScrapeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchAndScrapeError)} holds no value.");
    }

    private static Task<SearchAndScrapeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            408 => response.Json<Search408ErrorSearchAndScrape>().As(AsSearch408ErrorSearchAndScrape),
            500 => response.Json<Search500ErrorSearchAndScrape>().As(AsSearch500ErrorSearchAndScrape),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchAndScrapeError> Response { get; } = new(Create);
}
