using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class MapUrlsError : ApiError
{
    private readonly Optional<Map402ErrorMapUrls> _map402ErrorMapUrlsValue;

    private readonly Optional<Map429ErrorMapUrls> _map429ErrorMapUrlsValue;

    private readonly Optional<Map500ErrorMapUrls> _map500ErrorMapUrlsValue;

    private MapUrlsError(Optional<Map402ErrorMapUrls> map402ErrorMapUrlsValue,
        Optional<Map429ErrorMapUrls> map429ErrorMapUrlsValue,
        Optional<Map500ErrorMapUrls> map500ErrorMapUrlsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _map402ErrorMapUrlsValue = map402ErrorMapUrlsValue;
        _map429ErrorMapUrlsValue = map429ErrorMapUrlsValue;
        _map500ErrorMapUrlsValue = map500ErrorMapUrlsValue;
    }

    private static MapUrlsError AsMap402ErrorMapUrls(Map402ErrorMapUrls value) =>
        new(Optional<Map402ErrorMapUrls>.Some(value), default, default, default);

    private static MapUrlsError AsMap429ErrorMapUrls(Map429ErrorMapUrls value) =>
        new(default, Optional<Map429ErrorMapUrls>.Some(value), default, default);

    private static MapUrlsError AsMap500ErrorMapUrls(Map500ErrorMapUrls value) =>
        new(default, default, Optional<Map500ErrorMapUrls>.Some(value), default);

    private static MapUrlsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetMap402ErrorMapUrls([NotNullWhen(true)] out Map402ErrorMapUrls? value) =>
        _map402ErrorMapUrlsValue.TryGetValue(out value);

    public bool TryGetMap429ErrorMapUrls([NotNullWhen(true)] out Map429ErrorMapUrls? value) =>
        _map429ErrorMapUrlsValue.TryGetValue(out value);

    public bool TryGetMap500ErrorMapUrls([NotNullWhen(true)] out Map500ErrorMapUrls? value) =>
        _map500ErrorMapUrlsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Map402ErrorMapUrls, TResult> onMap402ErrorMapUrls,
        Func<Map429ErrorMapUrls, TResult> onMap429ErrorMapUrls,
        Func<Map500ErrorMapUrls, TResult> onMap500ErrorMapUrls,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMap402ErrorMapUrls(out var map402ErrorMapUrlsValue) => onMap402ErrorMapUrls(
                map402ErrorMapUrlsValue),
            _ when TryGetMap429ErrorMapUrls(out var map429ErrorMapUrlsValue) => onMap429ErrorMapUrls(
                map429ErrorMapUrlsValue),
            _ when TryGetMap500ErrorMapUrls(out var map500ErrorMapUrlsValue) => onMap500ErrorMapUrls(
                map500ErrorMapUrlsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(MapUrlsError)} holds no value.")
        };

    public void Match(Action<Map402ErrorMapUrls> onMap402ErrorMapUrls,
        Action<Map429ErrorMapUrls> onMap429ErrorMapUrls,
        Action<Map500ErrorMapUrls> onMap500ErrorMapUrls,
        Action<RawError> otherwise)
    {
        if (TryGetMap402ErrorMapUrls(out var map402ErrorMapUrlsValue)) onMap402ErrorMapUrls(map402ErrorMapUrlsValue);
        else if (TryGetMap429ErrorMapUrls(out var map429ErrorMapUrlsValue)) onMap429ErrorMapUrls(
            map429ErrorMapUrlsValue);
        else if (TryGetMap500ErrorMapUrls(out var map500ErrorMapUrlsValue)) onMap500ErrorMapUrls(
            map500ErrorMapUrlsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(MapUrlsError)} holds no value.");
    }

    private static Task<MapUrlsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Map402ErrorMapUrls>().As(AsMap402ErrorMapUrls),
            429 => response.Json<Map429ErrorMapUrls>().As(AsMap429ErrorMapUrls),
            500 => response.Json<Map500ErrorMapUrls>().As(AsMap500ErrorMapUrls),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MapUrlsError> Response { get; } = new(Create);
}
