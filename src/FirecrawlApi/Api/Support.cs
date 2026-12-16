using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FirecrawlApi.Core;
using FirecrawlApi.Core.Exceptions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Request;
using FirecrawlApi.Core.Response;
using FirecrawlApi.Errors;
using FirecrawlApi.Models;
using FirecrawlApi.Requests.Support;

namespace FirecrawlApi.Api;

public sealed class Support
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Support(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Ask the Firecrawl support agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SupportAskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AskSupportAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Diagnose Firecrawl job, account, and API usage issues with an AI support agent.
    /// </remarks>
    public Task<SupportAskResponse> AskSupportAgent(AskSupportAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/support/ask"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SupportAskResponse>(),
            AskSupportAgentError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ask the Firecrawl support agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SupportAskResponse"/> of <see cref="AskSupportAgentError"/> instance.</returns>
    /// <remarks>
    /// Diagnose Firecrawl job, account, and API usage issues with an AI support agent.
    /// </remarks>
    public Task<ApiResult<SupportAskResponse, AskSupportAgentError>> AskSupportAgentAsResult(AskSupportAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/support/ask"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SupportAskResponse>(),
            AskSupportAgentError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Firecrawl docs with citations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SupportDocsSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchSupportDocsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Answer Firecrawl documentation questions using the public docs corpus.
    /// </remarks>
    public Task<SupportDocsSearchResponse> SearchSupportDocs(SearchSupportDocsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/support/docs-search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SupportDocsSearchResponse>(),
            SearchSupportDocsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Firecrawl docs with citations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SupportDocsSearchResponse"/> of <see cref="SearchSupportDocsError"/> instance.</returns>
    /// <remarks>
    /// Answer Firecrawl documentation questions using the public docs corpus.
    /// </remarks>
    public Task<ApiResult<SupportDocsSearchResponse, SearchSupportDocsError>> SearchSupportDocsAsResult(SearchSupportDocsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/support/docs-search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SupportDocsSearchResponse>(),
            SearchSupportDocsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
