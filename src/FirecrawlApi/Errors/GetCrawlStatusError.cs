using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetCrawlStatusError : ApiError
{
    private readonly Optional<Crawl402Error1> _crawl402Error1Value;

    private readonly Optional<Crawl429Error1> _crawl429Error1Value;

    private readonly Optional<Crawl500Error1> _crawl500Error1Value;

    private GetCrawlStatusError(Optional<Crawl402Error1> crawl402Error1Value,
        Optional<Crawl429Error1> crawl429Error1Value,
        Optional<Crawl500Error1> crawl500Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _crawl402Error1Value = crawl402Error1Value;
        _crawl429Error1Value = crawl429Error1Value;
        _crawl500Error1Value = crawl500Error1Value;
    }

    private static GetCrawlStatusError AsCrawl402Error1(Crawl402Error1 value) =>
        new(Optional<Crawl402Error1>.Some(value), default, default, default);

    private static GetCrawlStatusError AsCrawl429Error1(Crawl429Error1 value) =>
        new(default, Optional<Crawl429Error1>.Some(value), default, default);

    private static GetCrawlStatusError AsCrawl500Error1(Crawl500Error1 value) =>
        new(default, default, Optional<Crawl500Error1>.Some(value), default);

    private static GetCrawlStatusError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCrawl402Error1(out Crawl402Error1 value) => _crawl402Error1Value.TryGetValue(out value);

    public bool TryGetCrawl429Error1(out Crawl429Error1 value) => _crawl429Error1Value.TryGetValue(out value);

    public bool TryGetCrawl500Error1(out Crawl500Error1 value) => _crawl500Error1Value.TryGetValue(out value);

    private static Task<GetCrawlStatusError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Crawl402Error1>().As(AsCrawl402Error1),
            429 => response.Json<Crawl429Error1>().As(AsCrawl429Error1),
            500 => response.Json<Crawl500Error1>().As(AsCrawl500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCrawlStatusError> Response { get; } = new(Create);
}
