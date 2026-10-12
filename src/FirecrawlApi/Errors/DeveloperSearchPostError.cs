using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Errors;

public sealed class DeveloperSearchPostError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeveloperSearchPostError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeveloperSearchPostError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static DeveloperSearchPostError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    private static Task<DeveloperSearchPostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 429 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeveloperSearchPostError> Response { get; } = new(Create);
}
