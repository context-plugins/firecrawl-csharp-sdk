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
using FirecrawlApi.Requests.Billing;

namespace FirecrawlApi.Api;

public sealed class Billing
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Billing(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get remaining credits for the authenticated team
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamCreditUsageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCreditUsageError"/> when the server returns an error response.</exception>
    public Task<TeamCreditUsageResponse> GetCreditUsage(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/team/credit-usage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamCreditUsageResponse>(),
            GetCreditUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get remaining credits for the authenticated team
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamCreditUsageResponse"/> of <see cref="GetCreditUsageError"/> instance.</returns>
    public Task<ApiResult<TeamCreditUsageResponse, GetCreditUsageError>> GetCreditUsageAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/team/credit-usage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamCreditUsageResponse>(),
            GetCreditUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get historical credit usage for the authenticated team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamCreditUsageHistoricalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHistoricalCreditUsageError"/> when the server returns an error response.</exception>
    public Task<TeamCreditUsageHistoricalResponse> GetHistoricalCreditUsage(GetHistoricalCreditUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/team/credit-usage/historical"),
            [],
            [new Param("byApiKey", request.ByApiKey)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamCreditUsageHistoricalResponse>(),
            GetHistoricalCreditUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get historical credit usage for the authenticated team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamCreditUsageHistoricalResponse"/> of <see cref="GetHistoricalCreditUsageError"/> instance.</returns>
    public Task<ApiResult<TeamCreditUsageHistoricalResponse, GetHistoricalCreditUsageError>> GetHistoricalCreditUsageAsResult(GetHistoricalCreditUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/team/credit-usage/historical"),
            [],
            [new Param("byApiKey", request.ByApiKey)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamCreditUsageHistoricalResponse>(),
            GetHistoricalCreditUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get historical token usage for the authenticated team (Extract only)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamTokenUsageHistoricalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHistoricalTokenUsageError"/> when the server returns an error response.</exception>
    public Task<TeamTokenUsageHistoricalResponse> GetHistoricalTokenUsage(GetHistoricalTokenUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/team/token-usage/historical"),
            [],
            [new Param("byApiKey", request.ByApiKey)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTokenUsageHistoricalResponse>(),
            GetHistoricalTokenUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get historical token usage for the authenticated team (Extract only)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamTokenUsageHistoricalResponse"/> of <see cref="GetHistoricalTokenUsageError"/> instance.</returns>
    public Task<ApiResult<TeamTokenUsageHistoricalResponse, GetHistoricalTokenUsageError>> GetHistoricalTokenUsageAsResult(GetHistoricalTokenUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/team/token-usage/historical"),
            [],
            [new Param("byApiKey", request.ByApiKey)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTokenUsageHistoricalResponse>(),
            GetHistoricalTokenUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get remaining tokens for the authenticated team (Extract only)
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamTokenUsageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTokenUsageError"/> when the server returns an error response.</exception>
    public Task<TeamTokenUsageResponse> GetTokenUsage(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/team/token-usage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTokenUsageResponse>(),
            GetTokenUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get remaining tokens for the authenticated team (Extract only)
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamTokenUsageResponse"/> of <see cref="GetTokenUsageError"/> instance.</returns>
    public Task<ApiResult<TeamTokenUsageResponse, GetTokenUsageError>> GetTokenUsageAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/team/token-usage"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTokenUsageResponse>(),
            GetTokenUsageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
