using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class InteractWithScrapeBrowserSessionError : ApiError
{
    private readonly Optional<ScrapeInteract400ErrorInteractWithScrapeBrowserSession> _scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue;

    private readonly Optional<ScrapeInteract402ErrorInteractWithScrapeBrowserSession> _scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue;

    private readonly Optional<ScrapeInteract403ErrorModel> _scrapeInteract403ErrorModelValue;

    private readonly Optional<ScrapeInteract404ErrorModel> _scrapeInteract404ErrorModelValue;

    private readonly Optional<ScrapeInteract409ErrorInteractWithScrapeBrowserSession> _scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue;

    private readonly Optional<ScrapeInteract410ErrorInteractWithScrapeBrowserSession> _scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue;

    private readonly Optional<ScrapeInteract429ErrorInteractWithScrapeBrowserSession> _scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue;

    private readonly Optional<ScrapeInteract502ErrorInteractWithScrapeBrowserSession> _scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue;

    private InteractWithScrapeBrowserSessionError(Optional<ScrapeInteract400ErrorInteractWithScrapeBrowserSession> scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue,
        Optional<ScrapeInteract402ErrorInteractWithScrapeBrowserSession> scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue,
        Optional<ScrapeInteract403ErrorModel> scrapeInteract403ErrorModelValue,
        Optional<ScrapeInteract404ErrorModel> scrapeInteract404ErrorModelValue,
        Optional<ScrapeInteract409ErrorInteractWithScrapeBrowserSession> scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue,
        Optional<ScrapeInteract410ErrorInteractWithScrapeBrowserSession> scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue,
        Optional<ScrapeInteract429ErrorInteractWithScrapeBrowserSession> scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue,
        Optional<ScrapeInteract502ErrorInteractWithScrapeBrowserSession> scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue =
            scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue;
        _scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue =
            scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue;
        _scrapeInteract403ErrorModelValue = scrapeInteract403ErrorModelValue;
        _scrapeInteract404ErrorModelValue = scrapeInteract404ErrorModelValue;
        _scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue =
            scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue;
        _scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue =
            scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue;
        _scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue =
            scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue;
        _scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue =
            scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue;
    }

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract400ErrorInteractWithScrapeBrowserSession(ScrapeInteract400ErrorInteractWithScrapeBrowserSession value) =>
        new(
            Optional<ScrapeInteract400ErrorInteractWithScrapeBrowserSession>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract402ErrorInteractWithScrapeBrowserSession(ScrapeInteract402ErrorInteractWithScrapeBrowserSession value) =>
        new(
            default,
            Optional<ScrapeInteract402ErrorInteractWithScrapeBrowserSession>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract403ErrorModel(ScrapeInteract403ErrorModel value) =>
        new(
            default,
            default,
            Optional<ScrapeInteract403ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract404ErrorModel(ScrapeInteract404ErrorModel value) =>
        new(
            default,
            default,
            default,
            Optional<ScrapeInteract404ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract409ErrorInteractWithScrapeBrowserSession(ScrapeInteract409ErrorInteractWithScrapeBrowserSession value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ScrapeInteract409ErrorInteractWithScrapeBrowserSession>.Some(value),
            default,
            default,
            default,
            default);

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract410ErrorInteractWithScrapeBrowserSession(ScrapeInteract410ErrorInteractWithScrapeBrowserSession value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ScrapeInteract410ErrorInteractWithScrapeBrowserSession>.Some(value),
            default,
            default,
            default);

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract429ErrorInteractWithScrapeBrowserSession(ScrapeInteract429ErrorInteractWithScrapeBrowserSession value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ScrapeInteract429ErrorInteractWithScrapeBrowserSession>.Some(value),
            default,
            default);

    private static InteractWithScrapeBrowserSessionError AsScrapeInteract502ErrorInteractWithScrapeBrowserSession(ScrapeInteract502ErrorInteractWithScrapeBrowserSession value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ScrapeInteract502ErrorInteractWithScrapeBrowserSession>.Some(value),
            default);

    private static InteractWithScrapeBrowserSessionError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetScrapeInteract400ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract400ErrorInteractWithScrapeBrowserSession? value) =>
        _scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue.TryGetValue(out value);

    public bool TryGetScrapeInteract402ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract402ErrorInteractWithScrapeBrowserSession? value) =>
        _scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue.TryGetValue(out value);

    public bool TryGetScrapeInteract403ErrorModel([NotNullWhen(true)] out ScrapeInteract403ErrorModel? value) =>
        _scrapeInteract403ErrorModelValue.TryGetValue(out value);

    public bool TryGetScrapeInteract404ErrorModel([NotNullWhen(true)] out ScrapeInteract404ErrorModel? value) =>
        _scrapeInteract404ErrorModelValue.TryGetValue(out value);

    public bool TryGetScrapeInteract409ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract409ErrorInteractWithScrapeBrowserSession? value) =>
        _scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue.TryGetValue(out value);

    public bool TryGetScrapeInteract410ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract410ErrorInteractWithScrapeBrowserSession? value) =>
        _scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue.TryGetValue(out value);

    public bool TryGetScrapeInteract429ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract429ErrorInteractWithScrapeBrowserSession? value) =>
        _scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue.TryGetValue(out value);

    public bool TryGetScrapeInteract502ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract502ErrorInteractWithScrapeBrowserSession? value) =>
        _scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ScrapeInteract400ErrorInteractWithScrapeBrowserSession, TResult> onScrapeInteract400ErrorInteractWithScrapeBrowserSession,
        Func<ScrapeInteract402ErrorInteractWithScrapeBrowserSession, TResult> onScrapeInteract402ErrorInteractWithScrapeBrowserSession,
        Func<ScrapeInteract403ErrorModel, TResult> onScrapeInteract403ErrorModel,
        Func<ScrapeInteract404ErrorModel, TResult> onScrapeInteract404ErrorModel,
        Func<ScrapeInteract409ErrorInteractWithScrapeBrowserSession, TResult> onScrapeInteract409ErrorInteractWithScrapeBrowserSession,
        Func<ScrapeInteract410ErrorInteractWithScrapeBrowserSession, TResult> onScrapeInteract410ErrorInteractWithScrapeBrowserSession,
        Func<ScrapeInteract429ErrorInteractWithScrapeBrowserSession, TResult> onScrapeInteract429ErrorInteractWithScrapeBrowserSession,
        Func<ScrapeInteract502ErrorInteractWithScrapeBrowserSession, TResult> onScrapeInteract502ErrorInteractWithScrapeBrowserSession,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetScrapeInteract400ErrorInteractWithScrapeBrowserSession(
                out var scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue) => onScrapeInteract400ErrorInteractWithScrapeBrowserSession(
                scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue),
            _ when TryGetScrapeInteract402ErrorInteractWithScrapeBrowserSession(
                out var scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue) => onScrapeInteract402ErrorInteractWithScrapeBrowserSession(
                scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue),
            _ when TryGetScrapeInteract403ErrorModel(
                out var scrapeInteract403ErrorModelValue) => onScrapeInteract403ErrorModel(
                scrapeInteract403ErrorModelValue),
            _ when TryGetScrapeInteract404ErrorModel(
                out var scrapeInteract404ErrorModelValue) => onScrapeInteract404ErrorModel(
                scrapeInteract404ErrorModelValue),
            _ when TryGetScrapeInteract409ErrorInteractWithScrapeBrowserSession(
                out var scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue) => onScrapeInteract409ErrorInteractWithScrapeBrowserSession(
                scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue),
            _ when TryGetScrapeInteract410ErrorInteractWithScrapeBrowserSession(
                out var scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue) => onScrapeInteract410ErrorInteractWithScrapeBrowserSession(
                scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue),
            _ when TryGetScrapeInteract429ErrorInteractWithScrapeBrowserSession(
                out var scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue) => onScrapeInteract429ErrorInteractWithScrapeBrowserSession(
                scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue),
            _ when TryGetScrapeInteract502ErrorInteractWithScrapeBrowserSession(
                out var scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue) => onScrapeInteract502ErrorInteractWithScrapeBrowserSession(
                scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(InteractWithScrapeBrowserSessionError)} holds no value.")
        };

    public void Match(Action<ScrapeInteract400ErrorInteractWithScrapeBrowserSession> onScrapeInteract400ErrorInteractWithScrapeBrowserSession,
        Action<ScrapeInteract402ErrorInteractWithScrapeBrowserSession> onScrapeInteract402ErrorInteractWithScrapeBrowserSession,
        Action<ScrapeInteract403ErrorModel> onScrapeInteract403ErrorModel,
        Action<ScrapeInteract404ErrorModel> onScrapeInteract404ErrorModel,
        Action<ScrapeInteract409ErrorInteractWithScrapeBrowserSession> onScrapeInteract409ErrorInteractWithScrapeBrowserSession,
        Action<ScrapeInteract410ErrorInteractWithScrapeBrowserSession> onScrapeInteract410ErrorInteractWithScrapeBrowserSession,
        Action<ScrapeInteract429ErrorInteractWithScrapeBrowserSession> onScrapeInteract429ErrorInteractWithScrapeBrowserSession,
        Action<ScrapeInteract502ErrorInteractWithScrapeBrowserSession> onScrapeInteract502ErrorInteractWithScrapeBrowserSession,
        Action<RawError> otherwise)
    {
        if (TryGetScrapeInteract400ErrorInteractWithScrapeBrowserSession(
            out var scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue)) onScrapeInteract400ErrorInteractWithScrapeBrowserSession(
            scrapeInteract400ErrorInteractWithScrapeBrowserSessionValue);
        else if (TryGetScrapeInteract402ErrorInteractWithScrapeBrowserSession(
            out var scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue)) onScrapeInteract402ErrorInteractWithScrapeBrowserSession(
            scrapeInteract402ErrorInteractWithScrapeBrowserSessionValue);
        else if (TryGetScrapeInteract403ErrorModel(
            out var scrapeInteract403ErrorModelValue)) onScrapeInteract403ErrorModel(scrapeInteract403ErrorModelValue);
        else if (TryGetScrapeInteract404ErrorModel(
            out var scrapeInteract404ErrorModelValue)) onScrapeInteract404ErrorModel(scrapeInteract404ErrorModelValue);
        else if (TryGetScrapeInteract409ErrorInteractWithScrapeBrowserSession(
            out var scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue)) onScrapeInteract409ErrorInteractWithScrapeBrowserSession(
            scrapeInteract409ErrorInteractWithScrapeBrowserSessionValue);
        else if (TryGetScrapeInteract410ErrorInteractWithScrapeBrowserSession(
            out var scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue)) onScrapeInteract410ErrorInteractWithScrapeBrowserSession(
            scrapeInteract410ErrorInteractWithScrapeBrowserSessionValue);
        else if (TryGetScrapeInteract429ErrorInteractWithScrapeBrowserSession(
            out var scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue)) onScrapeInteract429ErrorInteractWithScrapeBrowserSession(
            scrapeInteract429ErrorInteractWithScrapeBrowserSessionValue);
        else if (TryGetScrapeInteract502ErrorInteractWithScrapeBrowserSession(
            out var scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue)) onScrapeInteract502ErrorInteractWithScrapeBrowserSession(
            scrapeInteract502ErrorInteractWithScrapeBrowserSessionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(InteractWithScrapeBrowserSessionError)} holds no value.");
    }

    private static Task<InteractWithScrapeBrowserSessionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ScrapeInteract400ErrorInteractWithScrapeBrowserSession>().As(
                AsScrapeInteract400ErrorInteractWithScrapeBrowserSession),
            402 => response.Json<ScrapeInteract402ErrorInteractWithScrapeBrowserSession>().As(
                AsScrapeInteract402ErrorInteractWithScrapeBrowserSession),
            403 => response.Json<ScrapeInteract403ErrorModel>().As(AsScrapeInteract403ErrorModel),
            404 => response.Json<ScrapeInteract404ErrorModel>().As(AsScrapeInteract404ErrorModel),
            409 => response.Json<ScrapeInteract409ErrorInteractWithScrapeBrowserSession>().As(
                AsScrapeInteract409ErrorInteractWithScrapeBrowserSession),
            410 => response.Json<ScrapeInteract410ErrorInteractWithScrapeBrowserSession>().As(
                AsScrapeInteract410ErrorInteractWithScrapeBrowserSession),
            429 => response.Json<ScrapeInteract429ErrorInteractWithScrapeBrowserSession>().As(
                AsScrapeInteract429ErrorInteractWithScrapeBrowserSession),
            502 => response.Json<ScrapeInteract502ErrorInteractWithScrapeBrowserSession>().As(
                AsScrapeInteract502ErrorInteractWithScrapeBrowserSession),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<InteractWithScrapeBrowserSessionError> Response { get; } = new(Create);
}
