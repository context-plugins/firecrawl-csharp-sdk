using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GenerateLlmsTxtError : ApiError
{
    private readonly Optional<Llmstxt400Error1> _llmstxt400Error1Value;

    private GenerateLlmsTxtError(Optional<Llmstxt400Error1> llmstxt400Error1Value, Optional<RawError> fallback) : base(fallback)
    {
        _llmstxt400Error1Value = llmstxt400Error1Value;
    }

    private static GenerateLlmsTxtError AsLlmstxt400Error1(Llmstxt400Error1 value) =>
        new(Optional<Llmstxt400Error1>.Some(value), default);

    private static GenerateLlmsTxtError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetLlmstxt400Error1(out Llmstxt400Error1 value) =>
        _llmstxt400Error1Value.TryGetValue(out value);

    internal static Task<GenerateLlmsTxtError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            400 => FromJson<Llmstxt400Error1>(response, ct).As(AsLlmstxt400Error1),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GenerateLlmsTxtErrorResponse : IErrorResponse<GenerateLlmsTxtError>
{
    public static GenerateLlmsTxtErrorResponse Instance { get; } = new();

    private GenerateLlmsTxtErrorResponse()
    {
    }

    public Task<GenerateLlmsTxtError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GenerateLlmsTxtError.Create(response, ct);
}
