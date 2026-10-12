using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class MapUrlsError : ApiError
{
    private readonly Optional<Map402Error1> _map402Error1Value;

    private readonly Optional<Map429Error1> _map429Error1Value;

    private readonly Optional<Map500Error1> _map500Error1Value;

    private MapUrlsError(Optional<Map402Error1> map402Error1Value,
        Optional<Map429Error1> map429Error1Value,
        Optional<Map500Error1> map500Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _map402Error1Value = map402Error1Value;
        _map429Error1Value = map429Error1Value;
        _map500Error1Value = map500Error1Value;
    }

    private static MapUrlsError AsMap402Error1(Map402Error1 value) =>
        new(Optional<Map402Error1>.Some(value), default, default, default);

    private static MapUrlsError AsMap429Error1(Map429Error1 value) =>
        new(default, Optional<Map429Error1>.Some(value), default, default);

    private static MapUrlsError AsMap500Error1(Map500Error1 value) =>
        new(default, default, Optional<Map500Error1>.Some(value), default);

    private static MapUrlsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetMap402Error1(out Map402Error1 value) => _map402Error1Value.TryGetValue(out value);

    public bool TryGetMap429Error1(out Map429Error1 value) => _map429Error1Value.TryGetValue(out value);

    public bool TryGetMap500Error1(out Map500Error1 value) => _map500Error1Value.TryGetValue(out value);

    private static Task<MapUrlsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Map402Error1>().As(AsMap402Error1),
            429 => response.Json<Map429Error1>().As(AsMap429Error1),
            500 => response.Json<Map500Error1>().As(AsMap500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MapUrlsError> Response { get; } = new(Create);
}
