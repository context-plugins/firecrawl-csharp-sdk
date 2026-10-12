using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Errors;

public sealed class GetMonitorCheckError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetMonitorCheckError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetMonitorCheckError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static GetMonitorCheckError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    private static Task<GetMonitorCheckError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMonitorCheckError> Response { get; } = new(Create);
}
