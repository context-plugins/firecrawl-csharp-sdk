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

    public bool TryGetSupportProxyErrorResponse(out SupportProxyErrorResponse value) =>
        _supportProxyErrorResponseValue.TryGetValue(out value);

    private static Task<SearchSupportDocsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 503 or 504 => response.Json<SupportProxyErrorResponse>().As(AsSupportProxyErrorResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchSupportDocsError> Response { get; } = new(Create);
}
