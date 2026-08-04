using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetLlmsTxtStatusError : ApiError
{
    private readonly Optional<Llmstxt404Error1> _llmstxt404Error1Value;

    private GetLlmsTxtStatusError(Optional<Llmstxt404Error1> llmstxt404Error1Value, Optional<RawError> fallback) : base(fallback)
    {
        _llmstxt404Error1Value = llmstxt404Error1Value;
    }

    private static GetLlmsTxtStatusError AsLlmstxt404Error1(Llmstxt404Error1 value) =>
        new(Optional<Llmstxt404Error1>.Some(value), default);

    private static GetLlmsTxtStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetLlmstxt404Error1(out Llmstxt404Error1 value) =>
        _llmstxt404Error1Value.TryGetValue(out value);

    internal static Task<GetLlmsTxtStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            404 => FromJson<Llmstxt404Error1>(response, ct).As(AsLlmstxt404Error1),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetLlmsTxtStatusErrorResponse : IErrorResponse<GetLlmsTxtStatusError>
{
    public static GetLlmsTxtStatusErrorResponse Instance { get; } = new();

    private GetLlmsTxtStatusErrorResponse()
    {
    }

    public Task<GetLlmsTxtStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetLlmsTxtStatusError.Create(response, ct);
}
