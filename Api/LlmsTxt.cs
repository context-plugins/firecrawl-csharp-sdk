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

namespace FirecrawlApi.Api;

public sealed class LlmsTxt
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LlmsTxt(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Generate LLMs.txt for a website
    /// </summary>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LlmstxtResponse"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GenerateLlmsTxtError"/> when the server returns an error response.</exception>
    public Task<LlmstxtResponse> GenerateLlmsTxt(LlmstxtRequest body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/llmstxt"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<LlmstxtResponse>(),
            GenerateLlmsTxtErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Get the status and results of an LLMs.txt generation job
    /// </summary>
    /// <param name="id">The ID of the LLMs.txt generation job</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LlmstxtResponse1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetLlmsTxtStatusError"/> when the server returns an error response.</exception>
    public Task<LlmstxtResponse1> GetLlmsTxtStatus(Guid id,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/llmstxt/{id}"),
            [new TemplateParam("id", id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LlmstxtResponse1>(),
            GetLlmsTxtStatusErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);
}
