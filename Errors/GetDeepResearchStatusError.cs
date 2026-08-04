using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetDeepResearchStatusError : ApiError
{
    private readonly Optional<DeepResearch404Error1> _deepResearch404Error1Value;

    private GetDeepResearchStatusError(Optional<DeepResearch404Error1> deepResearch404Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _deepResearch404Error1Value = deepResearch404Error1Value;
    }

    private static GetDeepResearchStatusError AsDeepResearch404Error1(DeepResearch404Error1 value) =>
        new(Optional<DeepResearch404Error1>.Some(value), default);

    private static GetDeepResearchStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDeepResearch404Error1(out DeepResearch404Error1 value) =>
        _deepResearch404Error1Value.TryGetValue(out value);

    internal static Task<GetDeepResearchStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            404 => FromJson<DeepResearch404Error1>(response, ct).As(AsDeepResearch404Error1),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetDeepResearchStatusErrorResponse : IErrorResponse<GetDeepResearchStatusError>
{
    public static GetDeepResearchStatusErrorResponse Instance { get; } = new();

    private GetDeepResearchStatusErrorResponse()
    {
    }

    public Task<GetDeepResearchStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetDeepResearchStatusError.Create(response, ct);
}
