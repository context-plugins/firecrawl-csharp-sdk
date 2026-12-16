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
using FirecrawlApi.Requests.ThreatProtection;

namespace FirecrawlApi.Api;

public sealed class ThreatProtection
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ThreatProtection(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get the team's threat protection policy
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamThreatProtectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetThreatProtectionError"/> when the server returns an error response.</exception>
    public Task<TeamThreatProtectionResponse> GetThreatProtection(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/team/threat-protection"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamThreatProtectionResponse>(),
            GetThreatProtectionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the team's threat protection policy
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamThreatProtectionResponse"/> of <see cref="GetThreatProtectionError"/> instance.</returns>
    public Task<ApiResult<TeamThreatProtectionResponse, GetThreatProtectionError>> GetThreatProtectionAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/team/threat-protection"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamThreatProtectionResponse>(),
            GetThreatProtectionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the team's threat protection policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamThreatProtectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThreatProtectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full-document update. Unspecified fields reset to defaults. Enterprise feature, team admins only.
    /// </remarks>
    public Task<TeamThreatProtectionResponse> UpdateThreatProtection(UpdateThreatProtectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/team/threat-protection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TeamThreatProtectionResponse>(),
            UpdateThreatProtectionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the team's threat protection policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamThreatProtectionResponse"/> of <see cref="UpdateThreatProtectionError"/> instance.</returns>
    /// <remarks>
    /// Full-document update. Unspecified fields reset to defaults. Enterprise feature, team admins only.
    /// </remarks>
    public Task<ApiResult<TeamThreatProtectionResponse, UpdateThreatProtectionError>> UpdateThreatProtectionAsResult(UpdateThreatProtectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/team/threat-protection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TeamThreatProtectionResponse>(),
            UpdateThreatProtectionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
