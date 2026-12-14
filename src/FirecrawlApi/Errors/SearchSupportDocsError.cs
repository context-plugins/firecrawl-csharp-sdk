using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class SearchSupportDocsError : ApiError
{
    private readonly Optional<SupportProxyErrorResponse> _supportProxyErrorResponseValue;

    private SearchSupportDocsError(Optional<SupportProxyErrorResponse> supportProxyErrorResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _supportProxyErrorResponseValue = supportProxyErrorResponseValue;
    }

    private static SearchSupportDocsError AsSupportProxyErrorResponse(SupportProxyErrorResponse value) =>
        new(Optional<SupportProxyErrorResponse>.Some(value), default);

    private static SearchSupportDocsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetSupportProxyErrorResponse([NotNullWhen(true)] out SupportProxyErrorResponse? value) =>
        _supportProxyErrorResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SupportProxyErrorResponse, TResult> onSupportProxyErrorResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSupportProxyErrorResponse(
                out var supportProxyErrorResponseValue) => onSupportProxyErrorResponse(supportProxyErrorResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchSupportDocsError)} holds no value.")
        };

    public void Match(Action<SupportProxyErrorResponse> onSupportProxyErrorResponse, Action<RawError> otherwise)
    {
        if (TryGetSupportProxyErrorResponse(out var supportProxyErrorResponseValue)) onSupportProxyErrorResponse(
            supportProxyErrorResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchSupportDocsError)} holds no value.");
    }

    private static Task<SearchSupportDocsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 503 or 504 => response.Json<SupportProxyErrorResponse>().As(AsSupportProxyErrorResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchSupportDocsError> Response { get; } = new(Create);
}
