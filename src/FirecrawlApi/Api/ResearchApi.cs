using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FirecrawlApi.Core;
using FirecrawlApi.Core.Exceptions;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Request;
using FirecrawlApi.Core.Response;
using FirecrawlApi.Errors;
using FirecrawlApi.Models;
using FirecrawlApi.Models.AnyOf;
using FirecrawlApi.Requests.ResearchApi;

namespace FirecrawlApi.Api;

public sealed class ResearchApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ResearchApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Inspect or read a paper
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchResearchPapersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResearchGetPaperError"/> when the server returns an error response.</exception>
    public Task<SearchResearchPapersResponse> ResearchGetPaper(ResearchGetPaperRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search/research/papers/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("query", request.Query), new Param("k", request.K)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SearchResearchPapersResponse>(),
            ResearchGetPaperError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Inspect or read a paper
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SearchResearchPapersResponse"/> of <see cref="ResearchGetPaperError"/> instance.</returns>
    public Task<ApiResult<SearchResearchPapersResponse, ResearchGetPaperError>> ResearchGetPaperAsResult(ResearchGetPaperRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/search/research/papers/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("query", request.Query), new Param("k", request.K)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SearchResearchPapersResponse>(),
            ResearchGetPaperError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Find related papers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResearchSimilarPapersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResearchRelatedPapersError"/> when the server returns an error response.</exception>
    public Task<ResearchSimilarPapersResponse> ResearchRelatedPapers(ResearchRelatedPapersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search/research/papers/{id}/similar"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("intent", request.Intent),
                new Param("mode", request.Mode),
                new Param("k", request.K),
                new Param("rerank", request.Rerank),
                new Param("anchor", request.Anchor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResearchSimilarPapersResponse>(),
            ResearchRelatedPapersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Find related papers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ResearchSimilarPapersResponse"/> of <see cref="ResearchRelatedPapersError"/> instance.</returns>
    public Task<ApiResult<ResearchSimilarPapersResponse, ResearchRelatedPapersError>> ResearchRelatedPapersAsResult(ResearchRelatedPapersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/search/research/papers/{id}/similar"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("intent", request.Intent),
                new Param("mode", request.Mode),
                new Param("k", request.K),
                new Param("rerank", request.Rerank),
                new Param("anchor", request.Anchor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResearchSimilarPapersResponse>(),
            ResearchRelatedPapersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search papers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResearchSearchPapersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResearchSearchPapersError"/> when the server returns an error response.</exception>
    public Task<ResearchSearchPapersResponse> ResearchSearchPapers(ResearchSearchPapersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search/research/papers"),
            [],
            [
                new Param("query", request.Query),
                new Param("k", request.K),
                new Param("authors", request.Authors),
                new Param("categories", request.Categories),
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResearchSearchPapersResponse>(),
            ResearchSearchPapersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search papers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ResearchSearchPapersResponse"/> of <see cref="ResearchSearchPapersError"/> instance.</returns>
    public Task<ApiResult<ResearchSearchPapersResponse, ResearchSearchPapersError>> ResearchSearchPapersAsResult(ResearchSearchPapersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/search/research/papers"),
            [],
            [
                new Param("query", request.Query),
                new Param("k", request.K),
                new Param("authors", request.Authors),
                new Param("categories", request.Categories),
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResearchSearchPapersResponse>(),
            ResearchSearchPapersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
