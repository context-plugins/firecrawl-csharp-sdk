using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetCrawlStatusError : ApiError
{
    private readonly Optional<Crawl402ErrorModel> _crawl402ErrorModelValue;

    private readonly Optional<Crawl429ErrorModel> _crawl429ErrorModelValue;

    private readonly Optional<Crawl500ErrorModel> _crawl500ErrorModelValue;

    private GetCrawlStatusError(Optional<Crawl402ErrorModel> crawl402ErrorModelValue,
        Optional<Crawl429ErrorModel> crawl429ErrorModelValue,
        Optional<Crawl500ErrorModel> crawl500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _crawl402ErrorModelValue = crawl402ErrorModelValue;
        _crawl429ErrorModelValue = crawl429ErrorModelValue;
        _crawl500ErrorModelValue = crawl500ErrorModelValue;
    }

    private static GetCrawlStatusError AsCrawl402ErrorModel(Crawl402ErrorModel value) =>
        new(Optional<Crawl402ErrorModel>.Some(value), default, default, default);

    private static GetCrawlStatusError AsCrawl429ErrorModel(Crawl429ErrorModel value) =>
        new(default, Optional<Crawl429ErrorModel>.Some(value), default, default);

    private static GetCrawlStatusError AsCrawl500ErrorModel(Crawl500ErrorModel value) =>
        new(default, default, Optional<Crawl500ErrorModel>.Some(value), default);

    private static GetCrawlStatusError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCrawl402ErrorModel([NotNullWhen(true)] out Crawl402ErrorModel? value) =>
        _crawl402ErrorModelValue.TryGetValue(out value);

    public bool TryGetCrawl429ErrorModel([NotNullWhen(true)] out Crawl429ErrorModel? value) =>
        _crawl429ErrorModelValue.TryGetValue(out value);

    public bool TryGetCrawl500ErrorModel([NotNullWhen(true)] out Crawl500ErrorModel? value) =>
        _crawl500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Crawl402ErrorModel, TResult> onCrawl402ErrorModel,
        Func<Crawl429ErrorModel, TResult> onCrawl429ErrorModel,
        Func<Crawl500ErrorModel, TResult> onCrawl500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCrawl402ErrorModel(out var crawl402ErrorModelValue) => onCrawl402ErrorModel(
                crawl402ErrorModelValue),
            _ when TryGetCrawl429ErrorModel(out var crawl429ErrorModelValue) => onCrawl429ErrorModel(
                crawl429ErrorModelValue),
            _ when TryGetCrawl500ErrorModel(out var crawl500ErrorModelValue) => onCrawl500ErrorModel(
                crawl500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCrawlStatusError)} holds no value.")
        };

    public void Match(Action<Crawl402ErrorModel> onCrawl402ErrorModel,
        Action<Crawl429ErrorModel> onCrawl429ErrorModel,
        Action<Crawl500ErrorModel> onCrawl500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetCrawl402ErrorModel(out var crawl402ErrorModelValue)) onCrawl402ErrorModel(crawl402ErrorModelValue);
        else if (TryGetCrawl429ErrorModel(out var crawl429ErrorModelValue)) onCrawl429ErrorModel(
            crawl429ErrorModelValue);
        else if (TryGetCrawl500ErrorModel(out var crawl500ErrorModelValue)) onCrawl500ErrorModel(
            crawl500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCrawlStatusError)} holds no value.");
    }

    private static Task<GetCrawlStatusError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Crawl402ErrorModel>().As(AsCrawl402ErrorModel),
            429 => response.Json<Crawl429ErrorModel>().As(AsCrawl429ErrorModel),
            500 => response.Json<Crawl500ErrorModel>().As(AsCrawl500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCrawlStatusError> Response { get; } = new(Create);
}
