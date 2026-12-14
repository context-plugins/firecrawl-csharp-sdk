using System.Net.Http;
using FirecrawlApi.Api;
using FirecrawlApi.Core;
using FirecrawlApi.Core.Configuration;
using FirecrawlApi.Core.Logging;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi;

/// <summary>
/// API for interacting with Firecrawl services to perform web scraping and crawling tasks.
/// </summary>
public sealed class FirecrawlApiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public FirecrawlApiClient(HttpClient httpClient, FirecrawlApiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "FirecrawlApiClient/v2 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "v2"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("FIRECRAWL_API_LOG"),
            "FirecrawlApiClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Account Account => field ??= new Account(_rawClient, _server, _auth);

    public Agent Agent => field ??= new Agent(_rawClient, _server, _auth);

    public Billing Billing => field ??= new Billing(_rawClient, _server, _auth);

    public Crawling Crawling => field ??= new Crawling(_rawClient, _server, _auth);

    public Developer Developer => field ??= new Developer(_rawClient, _server, _auth);

    public Extraction Extraction => field ??= new Extraction(_rawClient, _server, _auth);

    public Feedback Feedback => field ??= new Feedback(_rawClient, _server, _auth);

    public Interact Interact => field ??= new Interact(_rawClient, _server, _auth);

    public Mapping Mapping => field ??= new Mapping(_rawClient, _server, _auth);

    public Miscellaneous Miscellaneous => field ??= new Miscellaneous(_rawClient, _server, _auth);

    public Monitoring Monitoring => field ??= new Monitoring(_rawClient, _server, _auth);

    public ResearchApi ResearchApi => field ??= new ResearchApi(_rawClient, _server, _auth);

    public Scraping Scraping => field ??= new Scraping(_rawClient, _server, _auth);

    public Search Search => field ??= new Search(_rawClient, _server, _auth);

    public Support Support => field ??= new Support(_rawClient, _server, _auth);

    public ThreatProtection ThreatProtection => field ??= new ThreatProtection(_rawClient, _server, _auth);
}
