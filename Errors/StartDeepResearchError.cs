using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class StartDeepResearchError : ApiError
{
    private readonly Optional<DeepResearch400Error1> _deepResearch400Error1Value;

    private StartDeepResearchError(Optional<DeepResearch400Error1> deepResearch400Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _deepResearch400Error1Value = deepResearch400Error1Value;
    }

    private static StartDeepResearchError AsDeepResearch400Error1(DeepResearch400Error1 value) =>
        new(Optional<DeepResearch400Error1>.Some(value), default);

    private static StartDeepResearchError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDeepResearch400Error1(out DeepResearch400Error1 value) =>
        _deepResearch400Error1Value.TryGetValue(out value);

    internal static Task<StartDeepResearchError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            400 => FromJson<DeepResearch400Error1>(response, ct).As(AsDeepResearch400Error1),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class StartDeepResearchErrorResponse : IErrorResponse<StartDeepResearchError>
{
    public static StartDeepResearchErrorResponse Instance { get; } = new();

    private StartDeepResearchErrorResponse()
    {
    }

    public Task<StartDeepResearchError> Map(HttpResponseMessage response, CancellationToken ct) =>
        StartDeepResearchError.Create(response, ct);
}
