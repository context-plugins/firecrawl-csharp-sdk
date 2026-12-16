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
using FirecrawlApi.Requests.Scraping;

namespace FirecrawlApi.Api;

public sealed class Scraping
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Scraping(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel a batch scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchScrapeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelBatchScrapeError"/> when the server returns an error response.</exception>
    public Task<BatchScrapeResponse> CancelBatchScrape(CancelBatchScrapeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/batch/scrape/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<BatchScrapeResponse>(),
            CancelBatchScrapeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel a batch scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchScrapeResponse"/> of <see cref="CancelBatchScrapeError"/> instance.</returns>
    public Task<ApiResult<BatchScrapeResponse, CancelBatchScrapeError>> CancelBatchScrapeAsResult(CancelBatchScrapeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/batch/scrape/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<BatchScrapeResponse>(),
            CancelBatchScrapeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the errors of a batch scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CrawlErrorsResponseObj"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBatchScrapeErrorsError"/> when the server returns an error response.</exception>
    public Task<CrawlErrorsResponseObj> GetBatchScrapeErrors(GetBatchScrapeErrorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/batch/scrape/{id}/errors"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CrawlErrorsResponseObj>(),
            GetBatchScrapeErrorsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the errors of a batch scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CrawlErrorsResponseObj"/> of <see cref="GetBatchScrapeErrorsError"/> instance.</returns>
    public Task<ApiResult<CrawlErrorsResponseObj, GetBatchScrapeErrorsError>> GetBatchScrapeErrorsAsResult(GetBatchScrapeErrorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/batch/scrape/{id}/errors"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CrawlErrorsResponseObj>(),
            GetBatchScrapeErrorsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the status of a batch scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchScrapeStatusResponseObj"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBatchScrapeStatusError"/> when the server returns an error response.</exception>
    public Task<BatchScrapeStatusResponseObj> GetBatchScrapeStatus(GetBatchScrapeStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/batch/scrape/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchScrapeStatusResponseObj>(),
            GetBatchScrapeStatusError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the status of a batch scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchScrapeStatusResponseObj"/> of <see cref="GetBatchScrapeStatusError"/> instance.</returns>
    public Task<ApiResult<BatchScrapeStatusResponseObj, GetBatchScrapeStatusError>> GetBatchScrapeStatusAsResult(GetBatchScrapeStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/batch/scrape/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchScrapeStatusResponseObj>(),
            GetBatchScrapeStatusError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the status of a scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScrapeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetScrapeStatusError"/> when the server returns an error response.</exception>
    public Task<ScrapeResponse> GetScrapeStatus(GetScrapeStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrape/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScrapeResponse>(),
            GetScrapeStatusError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the status of a scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ScrapeResponse"/> of <see cref="GetScrapeStatusError"/> instance.</returns>
    public Task<ApiResult<ScrapeResponse, GetScrapeStatusError>> GetScrapeStatusAsResult(GetScrapeStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/scrape/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScrapeResponse>(),
            GetScrapeStatusError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Interact with the browser session associated with a scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScrapeInteractResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InteractWithScrapeBrowserSessionError"/> when the server returns an error response.</exception>
    public Task<ScrapeInteractResponse> InteractWithScrapeBrowserSession(InteractWithScrapeBrowserSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrape/{jobId}/interact"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScrapeInteractResponse>(),
            InteractWithScrapeBrowserSessionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Interact with the browser session associated with a scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ScrapeInteractResponse"/> of <see cref="InteractWithScrapeBrowserSessionError"/> instance.</returns>
    public Task<ApiResult<ScrapeInteractResponse, InteractWithScrapeBrowserSessionError>> InteractWithScrapeBrowserSessionAsResult(InteractWithScrapeBrowserSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/scrape/{jobId}/interact"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScrapeInteractResponse>(),
            InteractWithScrapeBrowserSessionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload and parse a file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScrapeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ParseFileError"/> when the server returns an error response.</exception>
    public Task<ScrapeResponse> ParseFile(ParseFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/parse"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("options", request.Options, "application/json")),
            JsonResponse.Create<ScrapeResponse>(),
            ParseFileError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload and parse a file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ScrapeResponse"/> of <see cref="ParseFileError"/> instance.</returns>
    public Task<ApiResult<ScrapeResponse, ParseFileError>> ParseFileAsResult(ParseFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/parse"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("options", request.Options, "application/json")),
            JsonResponse.Create<ScrapeResponse>(),
            ParseFileError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scrape a single URL and optionally extract information using an LLM
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScrapeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ScrapeAndExtractFromUrlError"/> when the server returns an error response.</exception>
    public Task<ScrapeResponse> ScrapeAndExtractFromUrl(ScrapeAndExtractFromUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrape"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScrapeResponse>(),
            ScrapeAndExtractFromUrlError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scrape a single URL and optionally extract information using an LLM
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ScrapeResponse"/> of <see cref="ScrapeAndExtractFromUrlError"/> instance.</returns>
    public Task<ApiResult<ScrapeResponse, ScrapeAndExtractFromUrlError>> ScrapeAndExtractFromUrlAsResult(ScrapeAndExtractFromUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/scrape"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScrapeResponse>(),
            ScrapeAndExtractFromUrlError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scrape multiple URLs and optionally extract information using an LLM
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchScrapeResponseObj"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ScrapeAndExtractFromUrlsError"/> when the server returns an error response.</exception>
    public Task<BatchScrapeResponseObj> ScrapeAndExtractFromUrls(ScrapeAndExtractFromUrlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/batch/scrape"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchScrapeResponseObj>(),
            ScrapeAndExtractFromUrlsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scrape multiple URLs and optionally extract information using an LLM
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchScrapeResponseObj"/> of <see cref="ScrapeAndExtractFromUrlsError"/> instance.</returns>
    public Task<ApiResult<BatchScrapeResponseObj, ScrapeAndExtractFromUrlsError>> ScrapeAndExtractFromUrlsAsResult(ScrapeAndExtractFromUrlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/batch/scrape"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchScrapeResponseObj>(),
            ScrapeAndExtractFromUrlsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop the interactive browser session associated with a scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopInteractiveScrapeBrowserSessionError"/> when the server returns an error response.</exception>
    public Task<SuccessResponse> StopInteractiveScrapeBrowserSession(StopInteractiveScrapeBrowserSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/scrape/{jobId}/interact"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            StopInteractiveScrapeBrowserSessionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop the interactive browser session associated with a scrape job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SuccessResponse"/> of <see cref="StopInteractiveScrapeBrowserSessionError"/> instance.</returns>
    public Task<ApiResult<SuccessResponse, StopInteractiveScrapeBrowserSessionError>> StopInteractiveScrapeBrowserSessionAsResult(StopInteractiveScrapeBrowserSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/scrape/{jobId}/interact"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<SuccessResponse>(),
            StopInteractiveScrapeBrowserSessionError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
