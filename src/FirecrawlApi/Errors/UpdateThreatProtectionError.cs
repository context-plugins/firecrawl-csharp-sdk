using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Errors;

public sealed class UpdateThreatProtectionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private UpdateThreatProtectionError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static UpdateThreatProtectionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static UpdateThreatProtectionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    private static Task<UpdateThreatProtectionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateThreatProtectionError> Response { get; } = new(Create);
}
