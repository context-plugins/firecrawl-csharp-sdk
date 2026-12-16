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
using FirecrawlApi.Requests.Developer;

namespace FirecrawlApi.Api;

public sealed class Developer
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Developer(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Search the developer index
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeveloperSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeveloperSearchError"/> when the server returns an error response.</exception>
    public Task<DeveloperSearchResponse> DeveloperSearch(DeveloperSearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search/developer"),
            [],
            [
                new Param("query", request.Query),
                new Param("k", request.K),
                new Param("types", request.Types),
                new Param("repos", request.Repos),
                new Param("sources", request.Sources),
                new Param("skills", request.Skills),
                new Param("passages", request.Passages),
                new Param("language", request.Language),
                new Param("topic", request.Topic),
                new Param("license", request.License),
                new Param("min_stars", request.MinStars),
                new Param("max_stars", request.MaxStars),
                new Param("archived", request.Archived),
                new Param("fork", request.Fork),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DeveloperSearchResponse>(),
            DeveloperSearchError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search the developer index
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeveloperSearchResponse"/> of <see cref="DeveloperSearchError"/> instance.</returns>
    public Task<ApiResult<DeveloperSearchResponse, DeveloperSearchError>> DeveloperSearchAsResult(DeveloperSearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/search/developer"),
            [],
            [
                new Param("query", request.Query),
                new Param("k", request.K),
                new Param("types", request.Types),
                new Param("repos", request.Repos),
                new Param("sources", request.Sources),
                new Param("skills", request.Skills),
                new Param("passages", request.Passages),
                new Param("language", request.Language),
                new Param("topic", request.Topic),
                new Param("license", request.License),
                new Param("min_stars", request.MinStars),
                new Param("max_stars", request.MaxStars),
                new Param("archived", request.Archived),
                new Param("fork", request.Fork),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DeveloperSearchResponse>(),
            DeveloperSearchError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search the developer index
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeveloperSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeveloperSearchPostError"/> when the server returns an error response.</exception>
    public Task<DeveloperSearchResponse> DeveloperSearchPost(DeveloperSearchPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search/developer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeveloperSearchResponse>(),
            DeveloperSearchPostError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search the developer index
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeveloperSearchResponse"/> of <see cref="DeveloperSearchPostError"/> instance.</returns>
    public Task<ApiResult<DeveloperSearchResponse, DeveloperSearchPostError>> DeveloperSearchPostAsResult(DeveloperSearchPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/search/developer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeveloperSearchResponse>(),
            DeveloperSearchPostError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
