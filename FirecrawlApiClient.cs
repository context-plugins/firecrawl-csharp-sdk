using System.Net.Http;
using FirecrawlApi.Api;
using FirecrawlApi.Core;
using FirecrawlApi.Core.Logging;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi;

/// <summary>
/// API for interacting with Firecrawl services to perform web scraping and crawling tasks.
/// </summary>
public sealed class FirecrawlApiClient
{
    public FirecrawlApiClient(HttpClient httpClient, FirecrawlApiClientOptions options)
    {
        var server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory =
            new HeadersFactory([new HeaderParam("User-Agent", "FirecrawlApiClient/1.0.0 CSharp"),
                    new HeaderParam("X-APIMatic-Lang", "CSharp"),
                    new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
                    new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
                    new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
                    new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime)]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry);
        var httpLogger = new HttpLogger(options.Logging, "FirecrawlApiClient");
        var rawClient =
            new RawClient(httpClient, urlFactory, httpStatusPolicy, headersFactory, resiliencePipelineFactory, httpLogger);
        var auth = new AuthSchemes(options);
        Billing = new Billing(rawClient, server, auth);
        Crawling = new Crawling(rawClient, server, auth);
        Extraction = new Extraction(rawClient, server, auth);
        Feedback = new Feedback(rawClient, server, auth);
        LlmsTxt = new LlmsTxt(rawClient, server, auth);
        Mapping = new Mapping(rawClient, server, auth);
        Research = new Research(rawClient, server, auth);
        Scraping = new Scraping(rawClient, server, auth);
        Search = new Search(rawClient, server, auth);
    }

    public Billing Billing { get; }

    public Crawling Crawling { get; }

    public Extraction Extraction { get; }

    public Feedback Feedback { get; }

    public LlmsTxt LlmsTxt { get; }

    public Mapping Mapping { get; }

    public Research Research { get; }

    public Scraping Scraping { get; }

    public Search Search { get; }
}
