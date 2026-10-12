using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Errors;

public sealed class RunMonitorError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private RunMonitorError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static RunMonitorError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static RunMonitorError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    private static Task<RunMonitorError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            409 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RunMonitorError> Response { get; } = new(Create);
}
