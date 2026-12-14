using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class StopInteractiveScrapeBrowserSessionError : ApiError
{
    private readonly Optional<ScrapeInteract403ErrorModel> _scrapeInteract403ErrorModelValue;

    private readonly Optional<ScrapeInteract404ErrorModel> _scrapeInteract404ErrorModelValue;

    private StopInteractiveScrapeBrowserSessionError(Optional<ScrapeInteract403ErrorModel> scrapeInteract403ErrorModelValue,
        Optional<ScrapeInteract404ErrorModel> scrapeInteract404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _scrapeInteract403ErrorModelValue = scrapeInteract403ErrorModelValue;
        _scrapeInteract404ErrorModelValue = scrapeInteract404ErrorModelValue;
    }

    private static StopInteractiveScrapeBrowserSessionError AsScrapeInteract403ErrorModel(ScrapeInteract403ErrorModel value) =>
        new(Optional<ScrapeInteract403ErrorModel>.Some(value), default, default);

    private static StopInteractiveScrapeBrowserSessionError AsScrapeInteract404ErrorModel(ScrapeInteract404ErrorModel value) =>
        new(default, Optional<ScrapeInteract404ErrorModel>.Some(value), default);

    private static StopInteractiveScrapeBrowserSessionError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetScrapeInteract403ErrorModel([NotNullWhen(true)] out ScrapeInteract403ErrorModel? value) =>
        _scrapeInteract403ErrorModelValue.TryGetValue(out value);

    public bool TryGetScrapeInteract404ErrorModel([NotNullWhen(true)] out ScrapeInteract404ErrorModel? value) =>
        _scrapeInteract404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ScrapeInteract403ErrorModel, TResult> onScrapeInteract403ErrorModel,
        Func<ScrapeInteract404ErrorModel, TResult> onScrapeInteract404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetScrapeInteract403ErrorModel(
                out var scrapeInteract403ErrorModelValue) => onScrapeInteract403ErrorModel(
                scrapeInteract403ErrorModelValue),
            _ when TryGetScrapeInteract404ErrorModel(
                out var scrapeInteract404ErrorModelValue) => onScrapeInteract404ErrorModel(
                scrapeInteract404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(StopInteractiveScrapeBrowserSessionError)} holds no value.")
        };

    public void Match(Action<ScrapeInteract403ErrorModel> onScrapeInteract403ErrorModel,
        Action<ScrapeInteract404ErrorModel> onScrapeInteract404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetScrapeInteract403ErrorModel(out var scrapeInteract403ErrorModelValue)) onScrapeInteract403ErrorModel(
            scrapeInteract403ErrorModelValue);
        else if (TryGetScrapeInteract404ErrorModel(
            out var scrapeInteract404ErrorModelValue)) onScrapeInteract404ErrorModel(scrapeInteract404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StopInteractiveScrapeBrowserSessionError)} holds no value.");
    }

    private static Task<StopInteractiveScrapeBrowserSessionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<ScrapeInteract403ErrorModel>().As(AsScrapeInteract403ErrorModel),
            404 => response.Json<ScrapeInteract404ErrorModel>().As(AsScrapeInteract404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StopInteractiveScrapeBrowserSessionError> Response { get; } = new(Create);
}
