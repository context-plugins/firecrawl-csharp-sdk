# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [FirecrawlApiClient](src/FirecrawlApi/FirecrawlApiClient.cs)

## Account

> Source: [Account](src/FirecrawlApi/Api/Account.cs)

<details>
<summary><code>Task&lt;TeamActivityResponse&gt; GetActivity(GetActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your team's recent API activity from the last 24 hours. Returns metadata about each job including the job ID, which can be used with the corresponding GET endpoint (e.g. GET /crawl/{id}) to retrieve full results. Supports cursor-based pagination and filtering by endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.GetActivity(new GetActivityRequest());
    // TODO: Handle 'response' of type TeamActivityResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Account.GetActivityAsResult(new GetActivityRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamActivityResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetActivityRequest](src/FirecrawlApi/Requests/Account/GetActivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamActivityResponse](src/FirecrawlApi/Models/TeamActivityResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FirecrawlApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamActivityResponse, RawError&gt;&gt; GetActivityAsResult(GetActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Agent

> Source: [Agent](src/FirecrawlApi/Api/Agent.cs)

<details>
<summary><code>Task&lt;SuccessResponse&gt; CancelAgent(CancelAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agent.CancelAgent(new CancelAgentRequest
    {
        JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Agent.CancelAgentAsResult(new CancelAgentRequest
{
    JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelAgentRequest](src/FirecrawlApi/Requests/Agent/CancelAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/FirecrawlApi/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FirecrawlApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, RawError&gt;&gt; CancelAgentAsResult(CancelAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentResponseGetAgentStatus&gt; GetAgentStatus(GetAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agent.GetAgentStatus(new GetAgentStatusRequest
    {
        JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type AgentResponseGetAgentStatus
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Agent.GetAgentStatusAsResult(new GetAgentStatusRequest
{
    JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AgentResponseGetAgentStatus
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentStatusRequest](src/FirecrawlApi/Requests/Agent/GetAgentStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentResponseGetAgentStatus](src/FirecrawlApi/Models/AgentResponseGetAgentStatus.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FirecrawlApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AgentResponseGetAgentStatus, RawError&gt;&gt; GetAgentStatusAsResult(GetAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentResponse&gt; StartAgent(StartAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agent.StartAgent(new StartAgentRequest
    {
        Body = new AgentRequest { Prompt = "some example string" },
    });
    // TODO: Handle 'response' of type AgentResponse
}
catch (ApiException<StartAgentError> ex)
{
    if (ex.Error.TryGetAgent402ErrorStartAgent(out var error))
    {
        // TODO: Handle 'error' of type Agent402ErrorStartAgent
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Agent.StartAgentAsResult(new StartAgentRequest
{
    Body = new AgentRequest { Prompt = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AgentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAgent402ErrorStartAgent(out var payload))
    {
        // TODO: Handle 'payload' of type Agent402ErrorStartAgent
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAgentRequest](src/FirecrawlApi/Requests/Agent/StartAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentResponse](src/FirecrawlApi/Models/AgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[StartAgentError](src/FirecrawlApi/Errors/StartAgentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AgentResponse, StartAgentError&gt;&gt; StartAgentAsResult(StartAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Billing

> Source: [Billing](src/FirecrawlApi/Api/Billing.cs)

<details>
<summary><code>Task&lt;TeamCreditUsageResponse&gt; GetCreditUsage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Billing.GetCreditUsage();
    // TODO: Handle 'response' of type TeamCreditUsageResponse
}
catch (ApiException<GetCreditUsageError> ex)
{
    if (ex.Error.TryGetTeamCreditUsage404ErrorGetCreditUsage(out var error))
    {
        // TODO: Handle 'error' of type TeamCreditUsage404ErrorGetCreditUsage
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Billing.GetCreditUsageAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamCreditUsageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetTeamCreditUsage404ErrorGetCreditUsage(out var payload))
    {
        // TODO: Handle 'payload' of type TeamCreditUsage404ErrorGetCreditUsage
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamCreditUsageResponse](src/FirecrawlApi/Models/TeamCreditUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetCreditUsageError](src/FirecrawlApi/Errors/GetCreditUsageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamCreditUsageResponse, GetCreditUsageError&gt;&gt; GetCreditUsageAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TeamCreditUsageHistoricalResponse&gt; GetHistoricalCreditUsage(GetHistoricalCreditUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Billing.GetHistoricalCreditUsage(new GetHistoricalCreditUsageRequest());
    // TODO: Handle 'response' of type TeamCreditUsageHistoricalResponse
}
catch (ApiException<GetHistoricalCreditUsageError> ex)
{
    if (ex.Error.TryGetTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage(out var error))
    {
        // TODO: Handle 'error' of type TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Billing.GetHistoricalCreditUsageAsResult(new GetHistoricalCreditUsageRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamCreditUsageHistoricalResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage(out var payload))
    {
        // TODO: Handle 'payload' of type TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHistoricalCreditUsageRequest](src/FirecrawlApi/Requests/Billing/GetHistoricalCreditUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamCreditUsageHistoricalResponse](src/FirecrawlApi/Models/TeamCreditUsageHistoricalResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetHistoricalCreditUsageError](src/FirecrawlApi/Errors/GetHistoricalCreditUsageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamCreditUsageHistoricalResponse, GetHistoricalCreditUsageError&gt;&gt; GetHistoricalCreditUsageAsResult(GetHistoricalCreditUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TeamTokenUsageHistoricalResponse&gt; GetHistoricalTokenUsage(GetHistoricalTokenUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Billing.GetHistoricalTokenUsage(new GetHistoricalTokenUsageRequest());
    // TODO: Handle 'response' of type TeamTokenUsageHistoricalResponse
}
catch (ApiException<GetHistoricalTokenUsageError> ex)
{
    if (ex.Error.TryGetTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage(out var error))
    {
        // TODO: Handle 'error' of type TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Billing.GetHistoricalTokenUsageAsResult(new GetHistoricalTokenUsageRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamTokenUsageHistoricalResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage(out var payload))
    {
        // TODO: Handle 'payload' of type TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHistoricalTokenUsageRequest](src/FirecrawlApi/Requests/Billing/GetHistoricalTokenUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamTokenUsageHistoricalResponse](src/FirecrawlApi/Models/TeamTokenUsageHistoricalResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetHistoricalTokenUsageError](src/FirecrawlApi/Errors/GetHistoricalTokenUsageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamTokenUsageHistoricalResponse, GetHistoricalTokenUsageError&gt;&gt; GetHistoricalTokenUsageAsResult(GetHistoricalTokenUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TeamTokenUsageResponse&gt; GetTokenUsage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Billing.GetTokenUsage();
    // TODO: Handle 'response' of type TeamTokenUsageResponse
}
catch (ApiException<GetTokenUsageError> ex)
{
    if (ex.Error.TryGetTeamTokenUsage404ErrorGetTokenUsage(out var error))
    {
        // TODO: Handle 'error' of type TeamTokenUsage404ErrorGetTokenUsage
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Billing.GetTokenUsageAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamTokenUsageResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetTeamTokenUsage404ErrorGetTokenUsage(out var payload))
    {
        // TODO: Handle 'payload' of type TeamTokenUsage404ErrorGetTokenUsage
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamTokenUsageResponse](src/FirecrawlApi/Models/TeamTokenUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetTokenUsageError](src/FirecrawlApi/Errors/GetTokenUsageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamTokenUsageResponse, GetTokenUsageError&gt;&gt; GetTokenUsageAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Crawling

> Source: [Crawling](src/FirecrawlApi/Api/Crawling.cs)

<details>
<summary><code>Task&lt;CrawlResponseCancelCrawl&gt; CancelCrawl(CancelCrawlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.CancelCrawl(new CancelCrawlRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CrawlResponseCancelCrawl
}
catch (ApiException<CancelCrawlError> ex)
{
    if (ex.Error.TryGetCrawl404ErrorCancelCrawl(out var error))
    {
        // TODO: Handle 'error' of type Crawl404ErrorCancelCrawl
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crawling.CancelCrawlAsResult(new CancelCrawlRequest
{
    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrawlResponseCancelCrawl
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCrawl404ErrorCancelCrawl(out var payload))
    {
        // TODO: Handle 'payload' of type Crawl404ErrorCancelCrawl
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelCrawlRequest](src/FirecrawlApi/Requests/Crawling/CancelCrawlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlResponseCancelCrawl](src/FirecrawlApi/Models/CrawlResponseCancelCrawl.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[CancelCrawlError](src/FirecrawlApi/Errors/CancelCrawlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrawlResponseCancelCrawl, CancelCrawlError&gt;&gt; CancelCrawlAsResult(CancelCrawlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlParamsPreviewResponse&gt; CrawlParamsPreview(CrawlParamsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.CrawlParamsPreview(new CrawlParamsPreviewOperationRequest
    {
        Body = new CrawlParamsPreviewRequest { Url = "https://example.com", Prompt = "some example string" },
    });
    // TODO: Handle 'response' of type CrawlParamsPreviewResponse
}
catch (ApiException<CrawlParamsPreviewError> ex)
{
    if (ex.Error.TryGetCrawlParamsPreview400ErrorCrawlParamsPreview(out var error))
    {
        // TODO: Handle 'error' of type CrawlParamsPreview400ErrorCrawlParamsPreview
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crawling.CrawlParamsPreviewAsResult(new CrawlParamsPreviewOperationRequest
{
    Body = new CrawlParamsPreviewRequest { Url = "https://example.com", Prompt = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrawlParamsPreviewResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCrawlParamsPreview400ErrorCrawlParamsPreview(out var payload))
    {
        // TODO: Handle 'payload' of type CrawlParamsPreview400ErrorCrawlParamsPreview
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CrawlParamsPreviewOperationRequest](src/FirecrawlApi/Requests/Crawling/CrawlParamsPreviewOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlParamsPreviewResponse](src/FirecrawlApi/Models/CrawlParamsPreviewResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[CrawlParamsPreviewError](src/FirecrawlApi/Errors/CrawlParamsPreviewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrawlParamsPreviewResponse, CrawlParamsPreviewError&gt;&gt; CrawlParamsPreviewAsResult(CrawlParamsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlResponse&gt; CrawlUrls(CrawlUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.CrawlUrls(new CrawlUrlsRequest
    {
        Body = new CrawlRequest { Url = "https://example.com" },
    });
    // TODO: Handle 'response' of type CrawlResponse
}
catch (ApiException<CrawlUrlsError> ex)
{
    if (ex.Error.TryGetCrawl402ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Crawl402ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crawling.CrawlUrlsAsResult(new CrawlUrlsRequest
{
    Body = new CrawlRequest { Url = "https://example.com" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrawlResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCrawl402ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type Crawl402ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CrawlUrlsRequest](src/FirecrawlApi/Requests/Crawling/CrawlUrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlResponse](src/FirecrawlApi/Models/CrawlResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[CrawlUrlsError](src/FirecrawlApi/Errors/CrawlUrlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrawlResponse, CrawlUrlsError&gt;&gt; CrawlUrlsAsResult(CrawlUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlActiveResponse&gt; GetActiveCrawls(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.GetActiveCrawls();
    // TODO: Handle 'response' of type CrawlActiveResponse
}
catch (ApiException<GetActiveCrawlsError> ex)
{
    if (ex.Error.TryGetCrawlActive402ErrorGetActiveCrawls(out var error))
    {
        // TODO: Handle 'error' of type CrawlActive402ErrorGetActiveCrawls
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crawling.GetActiveCrawlsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrawlActiveResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCrawlActive402ErrorGetActiveCrawls(out var payload))
    {
        // TODO: Handle 'payload' of type CrawlActive402ErrorGetActiveCrawls
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlActiveResponse](src/FirecrawlApi/Models/CrawlActiveResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetActiveCrawlsError](src/FirecrawlApi/Errors/GetActiveCrawlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrawlActiveResponse, GetActiveCrawlsError&gt;&gt; GetActiveCrawlsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlErrorsResponseObj&gt; GetCrawlErrors(GetCrawlErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.GetCrawlErrors(new GetCrawlErrorsRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CrawlErrorsResponseObj
}
catch (ApiException<GetCrawlErrorsError> ex)
{
    if (ex.Error.TryGetCrawlErrors402ErrorGetCrawlErrors(out var error))
    {
        // TODO: Handle 'error' of type CrawlErrors402ErrorGetCrawlErrors
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crawling.GetCrawlErrorsAsResult(new GetCrawlErrorsRequest
{
    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrawlErrorsResponseObj
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCrawlErrors402ErrorGetCrawlErrors(out var payload))
    {
        // TODO: Handle 'payload' of type CrawlErrors402ErrorGetCrawlErrors
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrawlErrorsRequest](src/FirecrawlApi/Requests/Crawling/GetCrawlErrorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlErrorsResponseObj](src/FirecrawlApi/Models/CrawlErrorsResponseObj.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetCrawlErrorsError](src/FirecrawlApi/Errors/GetCrawlErrorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrawlErrorsResponseObj, GetCrawlErrorsError&gt;&gt; GetCrawlErrorsAsResult(GetCrawlErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlStatusResponseObj&gt; GetCrawlStatus(GetCrawlStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.GetCrawlStatus(new GetCrawlStatusRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CrawlStatusResponseObj
}
catch (ApiException<GetCrawlStatusError> ex)
{
    if (ex.Error.TryGetCrawl402ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Crawl402ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crawling.GetCrawlStatusAsResult(new GetCrawlStatusRequest
{
    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrawlStatusResponseObj
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetCrawl402ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type Crawl402ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrawlStatusRequest](src/FirecrawlApi/Requests/Crawling/GetCrawlStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlStatusResponseObj](src/FirecrawlApi/Models/CrawlStatusResponseObj.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetCrawlStatusError](src/FirecrawlApi/Errors/GetCrawlStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrawlStatusResponseObj, GetCrawlStatusError&gt;&gt; GetCrawlStatusAsResult(GetCrawlStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Developer

> Source: [Developer](src/FirecrawlApi/Api/Developer.cs)

<details>
<summary><code>Task&lt;DeveloperSearchResponse&gt; DeveloperSearch(DeveloperSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Developer.DeveloperSearch(new DeveloperSearchRequest
    {
        Query = "some example string",
        Language = "Rust",
        Topic = "async",
        License = "MIT",
    });
    // TODO: Handle 'response' of type DeveloperSearchResponse
}
catch (ApiException<DeveloperSearchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Developer.DeveloperSearchAsResult(new DeveloperSearchRequest
{
    Query = "some example string",
    Language = "Rust",
    Topic = "async",
    License = "MIT",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeveloperSearchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeveloperSearchRequest](src/FirecrawlApi/Requests/Developer/DeveloperSearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeveloperSearchResponse](src/FirecrawlApi/Models/DeveloperSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[DeveloperSearchError](src/FirecrawlApi/Errors/DeveloperSearchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeveloperSearchResponse, DeveloperSearchError&gt;&gt; DeveloperSearchAsResult(DeveloperSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeveloperSearchResponse&gt; DeveloperSearchPost(DeveloperSearchPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Developer.DeveloperSearchPost(new DeveloperSearchPostRequest
    {
        Body = new SearchDeveloperRequest
        {
            Query = "how do I configure retries",
            K = 10,
            Types = [TypesDoc.Issue, TypesDoc.PullRequest],
        },
    });
    // TODO: Handle 'response' of type DeveloperSearchResponse
}
catch (ApiException<DeveloperSearchPostError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Developer.DeveloperSearchPostAsResult(new DeveloperSearchPostRequest
{
    Body = new SearchDeveloperRequest
    {
        Query = "how do I configure retries",
        K = 10,
        Types = [TypesDoc.Issue, TypesDoc.PullRequest],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeveloperSearchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeveloperSearchPostRequest](src/FirecrawlApi/Requests/Developer/DeveloperSearchPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeveloperSearchResponse](src/FirecrawlApi/Models/DeveloperSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[DeveloperSearchPostError](src/FirecrawlApi/Errors/DeveloperSearchPostError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeveloperSearchResponse, DeveloperSearchPostError&gt;&gt; DeveloperSearchPostAsResult(DeveloperSearchPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Extraction

> Source: [Extraction](src/FirecrawlApi/Api/Extraction.cs)

<details>
<summary><code>Task&lt;ExtractResponse&gt; ExtractData(ExtractDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Extraction.ExtractData(new ExtractDataRequest
    {
        Body = new ExtractRequest { Urls = ["https://example.com"] },
    });
    // TODO: Handle 'response' of type ExtractResponse
}
catch (ApiException<ExtractDataError> ex)
{
    if (ex.Error.TryGetExtract400ErrorExtractData(out var error))
    {
        // TODO: Handle 'error' of type Extract400ErrorExtractData
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Extraction.ExtractDataAsResult(new ExtractDataRequest
{
    Body = new ExtractRequest { Urls = ["https://example.com"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ExtractResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetExtract400ErrorExtractData(out var payload))
    {
        // TODO: Handle 'payload' of type Extract400ErrorExtractData
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtractDataRequest](src/FirecrawlApi/Requests/Extraction/ExtractDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExtractResponse](src/FirecrawlApi/Models/ExtractResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ExtractDataError](src/FirecrawlApi/Errors/ExtractDataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ExtractResponse, ExtractDataError&gt;&gt; ExtractDataAsResult(ExtractDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExtractStatusResponse&gt; GetExtractStatus(GetExtractStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Extraction.GetExtractStatus(new GetExtractStatusRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ExtractStatusResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Extraction.GetExtractStatusAsResult(new GetExtractStatusRequest
{
    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ExtractStatusResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetExtractStatusRequest](src/FirecrawlApi/Requests/Extraction/GetExtractStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExtractStatusResponse](src/FirecrawlApi/Models/ExtractStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FirecrawlApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ExtractStatusResponse, RawError&gt;&gt; GetExtractStatusAsResult(GetExtractStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Feedback

> Source: [Feedback](src/FirecrawlApi/Api/Feedback.cs)

<details>
<summary><code>Task&lt;FeedbackResponse&gt; SubmitEndpointFeedback(SubmitEndpointFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Feedback.SubmitEndpointFeedback(new SubmitEndpointFeedbackRequest
    {
        Body = new EndpointFeedbackRequest
        {
            Rating = Rating.Good,
            Endpoint = Endpoint.Search,
            JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        },
    });
    // TODO: Handle 'response' of type FeedbackResponse
}
catch (ApiException<SubmitEndpointFeedbackError> ex)
{
    if (ex.Error.TryGetFeedbackErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type FeedbackErrorResponse
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Feedback.SubmitEndpointFeedbackAsResult(new SubmitEndpointFeedbackRequest
{
    Body = new EndpointFeedbackRequest
    {
        Rating = Rating.Good,
        Endpoint = Endpoint.Search,
        JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FeedbackResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFeedbackErrorResponse(out var payload))
    {
        // TODO: Handle 'payload' of type FeedbackErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitEndpointFeedbackRequest](src/FirecrawlApi/Requests/Feedback/SubmitEndpointFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FeedbackResponse](src/FirecrawlApi/Models/FeedbackResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[SubmitEndpointFeedbackError](src/FirecrawlApi/Errors/SubmitEndpointFeedbackError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FeedbackResponse, SubmitEndpointFeedbackError&gt;&gt; SubmitEndpointFeedbackAsResult(SubmitEndpointFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FeedbackResponse&gt; SubmitSearchFeedback(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Feedback.SubmitSearchFeedback(new SubmitSearchFeedbackRequest
    {
        JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new SearchFeedbackRequest { Rating = Rating.Good },
    });
    // TODO: Handle 'response' of type FeedbackResponse
}
catch (ApiException<SubmitSearchFeedbackError> ex)
{
    if (ex.Error.TryGetFeedbackErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type FeedbackErrorResponse
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Feedback.SubmitSearchFeedbackAsResult(new SubmitSearchFeedbackRequest
{
    JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new SearchFeedbackRequest { Rating = Rating.Good },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FeedbackResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFeedbackErrorResponse(out var payload))
    {
        // TODO: Handle 'payload' of type FeedbackErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitSearchFeedbackRequest](src/FirecrawlApi/Requests/Search/SubmitSearchFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FeedbackResponse](src/FirecrawlApi/Models/FeedbackResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[SubmitSearchFeedbackError](src/FirecrawlApi/Errors/SubmitSearchFeedbackError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FeedbackResponse, SubmitSearchFeedbackError&gt;&gt; SubmitSearchFeedbackAsResult(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Interact

> Source: [Interact](src/FirecrawlApi/Api/Interact.cs)

<details>
<summary><code>Task&lt;InteractResponse&gt; CreateBrowserSession(CreateBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Interact.CreateBrowserSession(new CreateBrowserSessionRequest
    {
        Body = new InteractRequest(),
    });
    // TODO: Handle 'response' of type InteractResponse
}
catch (ApiException<CreateBrowserSessionError> ex)
{
    if (ex.Error.TryGetInteract402ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Interact402ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Interact.CreateBrowserSessionAsResult(new CreateBrowserSessionRequest
{
    Body = new InteractRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InteractResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInteract402ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type Interact402ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBrowserSessionRequest](src/FirecrawlApi/Requests/Interact/CreateBrowserSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InteractResponse](src/FirecrawlApi/Models/InteractResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[CreateBrowserSessionError](src/FirecrawlApi/Errors/CreateBrowserSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InteractResponse, CreateBrowserSessionError&gt;&gt; CreateBrowserSessionAsResult(CreateBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InteractResponseDeleteBrowserSession&gt; DeleteBrowserSession(DeleteBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Interact.DeleteBrowserSession(new DeleteBrowserSessionRequest
    {
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type InteractResponseDeleteBrowserSession
}
catch (ApiException<DeleteBrowserSessionError> ex)
{
    if (ex.Error.TryGetInteract402ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Interact402ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Interact.DeleteBrowserSessionAsResult(new DeleteBrowserSessionRequest
{
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InteractResponseDeleteBrowserSession
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInteract402ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type Interact402ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBrowserSessionRequest](src/FirecrawlApi/Requests/Interact/DeleteBrowserSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InteractResponseDeleteBrowserSession](src/FirecrawlApi/Models/InteractResponseDeleteBrowserSession.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[DeleteBrowserSessionError](src/FirecrawlApi/Errors/DeleteBrowserSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InteractResponseDeleteBrowserSession, DeleteBrowserSessionError&gt;&gt; DeleteBrowserSessionAsResult(DeleteBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InteractExecuteResponse&gt; ExecuteBrowserCode(ExecuteBrowserCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Interact.ExecuteBrowserCode(new ExecuteBrowserCodeRequest
    {
        SessionId = "some example string",
        Body = new InteractExecuteRequest { Code = "some example string" },
    });
    // TODO: Handle 'response' of type InteractExecuteResponse
}
catch (ApiException<ExecuteBrowserCodeError> ex)
{
    if (ex.Error.TryGetInteractExecute402ErrorExecuteBrowserCode(out var error))
    {
        // TODO: Handle 'error' of type InteractExecute402ErrorExecuteBrowserCode
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Interact.ExecuteBrowserCodeAsResult(new ExecuteBrowserCodeRequest
{
    SessionId = "some example string",
    Body = new InteractExecuteRequest { Code = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InteractExecuteResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInteractExecute402ErrorExecuteBrowserCode(out var payload))
    {
        // TODO: Handle 'payload' of type InteractExecute402ErrorExecuteBrowserCode
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteBrowserCodeRequest](src/FirecrawlApi/Requests/Interact/ExecuteBrowserCodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InteractExecuteResponse](src/FirecrawlApi/Models/InteractExecuteResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ExecuteBrowserCodeError](src/FirecrawlApi/Errors/ExecuteBrowserCodeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InteractExecuteResponse, ExecuteBrowserCodeError&gt;&gt; ExecuteBrowserCodeAsResult(ExecuteBrowserCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InteractResponseListBrowserSessions&gt; ListBrowserSessions(ListBrowserSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Interact.ListBrowserSessions(new ListBrowserSessionsRequest());
    // TODO: Handle 'response' of type InteractResponseListBrowserSessions
}
catch (ApiException<ListBrowserSessionsError> ex)
{
    if (ex.Error.TryGetInteract402ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Interact402ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Interact.ListBrowserSessionsAsResult(new ListBrowserSessionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InteractResponseListBrowserSessions
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInteract402ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type Interact402ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBrowserSessionsRequest](src/FirecrawlApi/Requests/Interact/ListBrowserSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InteractResponseListBrowserSessions](src/FirecrawlApi/Models/InteractResponseListBrowserSessions.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ListBrowserSessionsError](src/FirecrawlApi/Errors/ListBrowserSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InteractResponseListBrowserSessions, ListBrowserSessionsError&gt;&gt; ListBrowserSessionsAsResult(ListBrowserSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mapping

> Source: [Mapping](src/FirecrawlApi/Api/Mapping.cs)

<details>
<summary><code>Task&lt;MapResponse&gt; MapUrls(MapUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mapping.MapUrls(new MapUrlsRequest
    {
        Body = new MapRequest { Url = "https://example.com" },
    });
    // TODO: Handle 'response' of type MapResponse
}
catch (ApiException<MapUrlsError> ex)
{
    if (ex.Error.TryGetMap402ErrorMapUrls(out var error))
    {
        // TODO: Handle 'error' of type Map402ErrorMapUrls
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Mapping.MapUrlsAsResult(new MapUrlsRequest
{
    Body = new MapRequest { Url = "https://example.com" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MapResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetMap402ErrorMapUrls(out var payload))
    {
        // TODO: Handle 'payload' of type Map402ErrorMapUrls
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MapUrlsRequest](src/FirecrawlApi/Requests/Mapping/MapUrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MapResponse](src/FirecrawlApi/Models/MapResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[MapUrlsError](src/FirecrawlApi/Errors/MapUrlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MapResponse, MapUrlsError&gt;&gt; MapUrlsAsResult(MapUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Miscellaneous

> Source: [Miscellaneous](src/FirecrawlApi/Api/Miscellaneous.cs)

<details>
<summary><code>Task&lt;TeamQueueStatusResponse&gt; GetQueueStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Miscellaneous.GetQueueStatus();
    // TODO: Handle 'response' of type TeamQueueStatusResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Miscellaneous.GetQueueStatusAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamQueueStatusResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamQueueStatusResponse](src/FirecrawlApi/Models/TeamQueueStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FirecrawlApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamQueueStatusResponse, RawError&gt;&gt; GetQueueStatusAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Monitoring

> Source: [Monitoring](src/FirecrawlApi/Api/Monitoring.cs)

<details>
<summary><code>Task&lt;MonitorResponse&gt; CreateMonitor(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.CreateMonitor(new CreateMonitorRequest
    {
        Body = new MonitorCreateRequest
        {
            Name = "Blog monitor",
            Schedule = new MonitorSchedule { Text = "every 30 minutes", Timezone = "UTC" },
            Notification = new MonitorNotification
            {
                Email = new Email { Enabled = true, Recipients = ["alerts@example.com"], IncludeDiffs = true },
            },
            Targets = [new ScrapeTarget { Type = TypeEnum.Scrape, Urls = ["https://example.com/blog"] }],
            Goal = "Notify me when a new blog post is published or the headline changes",
        },
    });
    // TODO: Handle 'response' of type MonitorResponse
}
catch (ApiException<CreateMonitorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.CreateMonitorAsResult(new CreateMonitorRequest
{
    Body = new MonitorCreateRequest
    {
        Name = "Blog monitor",
        Schedule = new MonitorSchedule { Text = "every 30 minutes", Timezone = "UTC" },
        Notification = new MonitorNotification
        {
            Email = new Email { Enabled = true, Recipients = ["alerts@example.com"], IncludeDiffs = true },
        },
        Targets = [new ScrapeTarget { Type = TypeEnum.Scrape, Urls = ["https://example.com/blog"] }],
        Goal = "Notify me when a new blog post is published or the headline changes",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MonitorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMonitorRequest](src/FirecrawlApi/Requests/Monitoring/CreateMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MonitorResponse](src/FirecrawlApi/Models/MonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[CreateMonitorError](src/FirecrawlApi/Errors/CreateMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MonitorResponse, CreateMonitorError&gt;&gt; CreateMonitorAsResult(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; DeleteMonitor(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.DeleteMonitor(new DeleteMonitorRequest
    {
        MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<DeleteMonitorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.DeleteMonitorAsResult(new DeleteMonitorRequest
{
    MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMonitorRequest](src/FirecrawlApi/Requests/Monitoring/DeleteMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/FirecrawlApi/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[DeleteMonitorError](src/FirecrawlApi/Errors/DeleteMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, DeleteMonitorError&gt;&gt; DeleteMonitorAsResult(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MonitorResponse&gt; GetMonitor(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.GetMonitor(new GetMonitorRequest
    {
        MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type MonitorResponse
}
catch (ApiException<GetMonitorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.GetMonitorAsResult(new GetMonitorRequest
{
    MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MonitorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMonitorRequest](src/FirecrawlApi/Requests/Monitoring/GetMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MonitorResponse](src/FirecrawlApi/Models/MonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetMonitorError](src/FirecrawlApi/Errors/GetMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MonitorResponse, GetMonitorError&gt;&gt; GetMonitorAsResult(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MonitorCheckDetailResponse&gt; GetMonitorCheck(GetMonitorCheckRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.GetMonitorCheck(new GetMonitorCheckRequest
    {
        MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        CheckId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type MonitorCheckDetailResponse
}
catch (ApiException<GetMonitorCheckError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.GetMonitorCheckAsResult(new GetMonitorCheckRequest
{
    MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    CheckId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MonitorCheckDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMonitorCheckRequest](src/FirecrawlApi/Requests/Monitoring/GetMonitorCheckRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MonitorCheckDetailResponse](src/FirecrawlApi/Models/MonitorCheckDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetMonitorCheckError](src/FirecrawlApi/Errors/GetMonitorCheckError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MonitorCheckDetailResponse, GetMonitorCheckError&gt;&gt; GetMonitorCheckAsResult(GetMonitorCheckRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MonitorCheckListResponse&gt; ListMonitorChecks(ListMonitorChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.ListMonitorChecks(new ListMonitorChecksRequest
    {
        MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type MonitorCheckListResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.ListMonitorChecksAsResult(new ListMonitorChecksRequest
{
    MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MonitorCheckListResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMonitorChecksRequest](src/FirecrawlApi/Requests/Monitoring/ListMonitorChecksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MonitorCheckListResponse](src/FirecrawlApi/Models/MonitorCheckListResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FirecrawlApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MonitorCheckListResponse, RawError&gt;&gt; ListMonitorChecksAsResult(ListMonitorChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MonitorListResponse&gt; ListMonitors(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.ListMonitors(new ListMonitorsRequest());
    // TODO: Handle 'response' of type MonitorListResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.ListMonitorsAsResult(new ListMonitorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MonitorListResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMonitorsRequest](src/FirecrawlApi/Requests/Monitoring/ListMonitorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MonitorListResponse](src/FirecrawlApi/Models/MonitorListResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/FirecrawlApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MonitorListResponse, RawError&gt;&gt; ListMonitorsAsResult(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MonitorRunResponse&gt; RunMonitor(RunMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.RunMonitor(new RunMonitorRequest
    {
        MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type MonitorRunResponse
}
catch (ApiException<RunMonitorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.RunMonitorAsResult(new RunMonitorRequest
{
    MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MonitorRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RunMonitorRequest](src/FirecrawlApi/Requests/Monitoring/RunMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MonitorRunResponse](src/FirecrawlApi/Models/MonitorRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[RunMonitorError](src/FirecrawlApi/Errors/RunMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MonitorRunResponse, RunMonitorError&gt;&gt; RunMonitorAsResult(RunMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MonitorResponse&gt; UpdateMonitor(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitoring.UpdateMonitor(new UpdateMonitorRequest
    {
        MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new MonitorUpdateRequest
        {
            Schedule = new MonitorSchedule { Text = "every 15 minutes starting at :07" },
            Status = Status.Active,
        },
    });
    // TODO: Handle 'response' of type MonitorResponse
}
catch (ApiException<UpdateMonitorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitoring.UpdateMonitorAsResult(new UpdateMonitorRequest
{
    MonitorId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new MonitorUpdateRequest
    {
        Schedule = new MonitorSchedule { Text = "every 15 minutes starting at :07" },
        Status = Status.Active,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MonitorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMonitorRequest](src/FirecrawlApi/Requests/Monitoring/UpdateMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MonitorResponse](src/FirecrawlApi/Models/MonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[UpdateMonitorError](src/FirecrawlApi/Errors/UpdateMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MonitorResponse, UpdateMonitorError&gt;&gt; UpdateMonitorAsResult(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResearchApi

> Source: [ResearchApi](src/FirecrawlApi/Api/ResearchApi.cs)

<details>
<summary><code>Task&lt;SearchResearchPapersResponse&gt; ResearchGetPaper(ResearchGetPaperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResearchApi.ResearchGetPaper(new ResearchGetPaperRequest
    {
        Id = "2014215642691656232",
    });
    // TODO: Handle 'response' of type SearchResearchPapersResponse
}
catch (ApiException<ResearchGetPaperError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResearchApi.ResearchGetPaperAsResult(new ResearchGetPaperRequest
{
    Id = "2014215642691656232",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchResearchPapersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResearchGetPaperRequest](src/FirecrawlApi/Requests/ResearchApi/ResearchGetPaperRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchResearchPapersResponse](src/FirecrawlApi/Models/AnyOf/SearchResearchPapersResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ResearchGetPaperError](src/FirecrawlApi/Errors/ResearchGetPaperError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchResearchPapersResponse, ResearchGetPaperError&gt;&gt; ResearchGetPaperAsResult(ResearchGetPaperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResearchSimilarPapersResponse&gt; ResearchRelatedPapers(ResearchRelatedPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResearchApi.ResearchRelatedPapers(new ResearchRelatedPapersRequest
    {
        Id = "2014215642691656232",
        Intent = "some example string",
    });
    // TODO: Handle 'response' of type ResearchSimilarPapersResponse
}
catch (ApiException<ResearchRelatedPapersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResearchApi.ResearchRelatedPapersAsResult(new ResearchRelatedPapersRequest
{
    Id = "2014215642691656232",
    Intent = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResearchSimilarPapersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResearchRelatedPapersRequest](src/FirecrawlApi/Requests/ResearchApi/ResearchRelatedPapersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResearchSimilarPapersResponse](src/FirecrawlApi/Models/ResearchSimilarPapersResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ResearchRelatedPapersError](src/FirecrawlApi/Errors/ResearchRelatedPapersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResearchSimilarPapersResponse, ResearchRelatedPapersError&gt;&gt; ResearchRelatedPapersAsResult(ResearchRelatedPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResearchSearchPapersResponse&gt; ResearchSearchPapers(ResearchSearchPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResearchApi.ResearchSearchPapers(new ResearchSearchPapersRequest
    {
        Query = "some example string",
    });
    // TODO: Handle 'response' of type ResearchSearchPapersResponse
}
catch (ApiException<ResearchSearchPapersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResearchApi.ResearchSearchPapersAsResult(new ResearchSearchPapersRequest
{
    Query = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResearchSearchPapersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResearchSearchPapersRequest](src/FirecrawlApi/Requests/ResearchApi/ResearchSearchPapersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResearchSearchPapersResponse](src/FirecrawlApi/Models/ResearchSearchPapersResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ResearchSearchPapersError](src/FirecrawlApi/Errors/ResearchSearchPapersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResearchSearchPapersResponse, ResearchSearchPapersError&gt;&gt; ResearchSearchPapersAsResult(ResearchSearchPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scraping

> Source: [Scraping](src/FirecrawlApi/Api/Scraping.cs)

<details>
<summary><code>Task&lt;BatchScrapeResponse&gt; CancelBatchScrape(CancelBatchScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.CancelBatchScrape(new CancelBatchScrapeRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type BatchScrapeResponse
}
catch (ApiException<CancelBatchScrapeError> ex)
{
    if (ex.Error.TryGetBatchScrape404ErrorCancelBatchScrape(out var error))
    {
        // TODO: Handle 'error' of type BatchScrape404ErrorCancelBatchScrape
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.CancelBatchScrapeAsResult(new CancelBatchScrapeRequest
{
    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchScrapeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBatchScrape404ErrorCancelBatchScrape(out var payload))
    {
        // TODO: Handle 'payload' of type BatchScrape404ErrorCancelBatchScrape
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelBatchScrapeRequest](src/FirecrawlApi/Requests/Scraping/CancelBatchScrapeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchScrapeResponse](src/FirecrawlApi/Models/BatchScrapeResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[CancelBatchScrapeError](src/FirecrawlApi/Errors/CancelBatchScrapeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchScrapeResponse, CancelBatchScrapeError&gt;&gt; CancelBatchScrapeAsResult(CancelBatchScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlErrorsResponseObj&gt; GetBatchScrapeErrors(GetBatchScrapeErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.GetBatchScrapeErrors(new GetBatchScrapeErrorsRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CrawlErrorsResponseObj
}
catch (ApiException<GetBatchScrapeErrorsError> ex)
{
    if (ex.Error.TryGetBatchScrapeErrors402ErrorGetBatchScrapeErrors(out var error))
    {
        // TODO: Handle 'error' of type BatchScrapeErrors402ErrorGetBatchScrapeErrors
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.GetBatchScrapeErrorsAsResult(new GetBatchScrapeErrorsRequest
{
    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrawlErrorsResponseObj
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBatchScrapeErrors402ErrorGetBatchScrapeErrors(out var payload))
    {
        // TODO: Handle 'payload' of type BatchScrapeErrors402ErrorGetBatchScrapeErrors
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBatchScrapeErrorsRequest](src/FirecrawlApi/Requests/Scraping/GetBatchScrapeErrorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlErrorsResponseObj](src/FirecrawlApi/Models/CrawlErrorsResponseObj.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetBatchScrapeErrorsError](src/FirecrawlApi/Errors/GetBatchScrapeErrorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrawlErrorsResponseObj, GetBatchScrapeErrorsError&gt;&gt; GetBatchScrapeErrorsAsResult(GetBatchScrapeErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchScrapeStatusResponseObj&gt; GetBatchScrapeStatus(GetBatchScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.GetBatchScrapeStatus(new GetBatchScrapeStatusRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type BatchScrapeStatusResponseObj
}
catch (ApiException<GetBatchScrapeStatusError> ex)
{
    if (ex.Error.TryGetBatchScrape402ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type BatchScrape402ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.GetBatchScrapeStatusAsResult(new GetBatchScrapeStatusRequest
{
    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchScrapeStatusResponseObj
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBatchScrape402ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type BatchScrape402ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBatchScrapeStatusRequest](src/FirecrawlApi/Requests/Scraping/GetBatchScrapeStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchScrapeStatusResponseObj](src/FirecrawlApi/Models/BatchScrapeStatusResponseObj.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetBatchScrapeStatusError](src/FirecrawlApi/Errors/GetBatchScrapeStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchScrapeStatusResponseObj, GetBatchScrapeStatusError&gt;&gt; GetBatchScrapeStatusAsResult(GetBatchScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScrapeResponse&gt; GetScrapeStatus(GetScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.GetScrapeStatus(new GetScrapeStatusRequest
    {
        JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ScrapeResponse
}
catch (ApiException<GetScrapeStatusError> ex)
{
    if (ex.Error.TryGetScrape402ErrorGetScrapeStatusModel(out var error))
    {
        // TODO: Handle 'error' of type Scrape402ErrorGetScrapeStatusModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.GetScrapeStatusAsResult(new GetScrapeStatusRequest
{
    JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ScrapeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetScrape402ErrorGetScrapeStatusModel(out var payload))
    {
        // TODO: Handle 'payload' of type Scrape402ErrorGetScrapeStatusModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScrapeStatusRequest](src/FirecrawlApi/Requests/Scraping/GetScrapeStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScrapeResponse](src/FirecrawlApi/Models/ScrapeResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetScrapeStatusError](src/FirecrawlApi/Errors/GetScrapeStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ScrapeResponse, GetScrapeStatusError&gt;&gt; GetScrapeStatusAsResult(GetScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScrapeInteractResponse&gt; InteractWithScrapeBrowserSession(InteractWithScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.InteractWithScrapeBrowserSession(new InteractWithScrapeBrowserSessionRequest
    {
        JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new ScrapeInteractRequest { Code = "some example string" },
    });
    // TODO: Handle 'response' of type ScrapeInteractResponse
}
catch (ApiException<InteractWithScrapeBrowserSessionError> ex)
{
    if (ex.Error.TryGetScrapeInteract400ErrorInteractWithScrapeBrowserSession(out var error))
    {
        // TODO: Handle 'error' of type ScrapeInteract400ErrorInteractWithScrapeBrowserSession
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.InteractWithScrapeBrowserSessionAsResult(new InteractWithScrapeBrowserSessionRequest
{
    JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new ScrapeInteractRequest { Code = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ScrapeInteractResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetScrapeInteract400ErrorInteractWithScrapeBrowserSession(out var payload))
    {
        // TODO: Handle 'payload' of type ScrapeInteract400ErrorInteractWithScrapeBrowserSession
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InteractWithScrapeBrowserSessionRequest](src/FirecrawlApi/Requests/Scraping/InteractWithScrapeBrowserSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScrapeInteractResponse](src/FirecrawlApi/Models/ScrapeInteractResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[InteractWithScrapeBrowserSessionError](src/FirecrawlApi/Errors/InteractWithScrapeBrowserSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ScrapeInteractResponse, InteractWithScrapeBrowserSessionError&gt;&gt; InteractWithScrapeBrowserSessionAsResult(InteractWithScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScrapeResponse&gt; ParseFile(ParseFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.ParseFile(new ParseFileRequest { File = Array.Empty<byte>() });
    // TODO: Handle 'response' of type ScrapeResponse
}
catch (ApiException<ParseFileError> ex)
{
    if (ex.Error.TryGetParse400ErrorParseFile(out var error))
    {
        // TODO: Handle 'error' of type Parse400ErrorParseFile
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.ParseFileAsResult(new ParseFileRequest { File = Array.Empty<byte>() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ScrapeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetParse400ErrorParseFile(out var payload))
    {
        // TODO: Handle 'payload' of type Parse400ErrorParseFile
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ParseFileRequest](src/FirecrawlApi/Requests/Scraping/ParseFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScrapeResponse](src/FirecrawlApi/Models/ScrapeResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ParseFileError](src/FirecrawlApi/Errors/ParseFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ScrapeResponse, ParseFileError&gt;&gt; ParseFileAsResult(ParseFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScrapeResponse&gt; ScrapeAndExtractFromUrl(ScrapeAndExtractFromUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.ScrapeAndExtractFromUrl(new ScrapeAndExtractFromUrlRequest
    {
        Body = new ScrapeRequest { Url = "https://example.com" },
    });
    // TODO: Handle 'response' of type ScrapeResponse
}
catch (ApiException<ScrapeAndExtractFromUrlError> ex)
{
    if (ex.Error.TryGetScrape402ErrorScrapeAndExtractFromUrl(out var error))
    {
        // TODO: Handle 'error' of type Scrape402ErrorScrapeAndExtractFromUrl
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.ScrapeAndExtractFromUrlAsResult(new ScrapeAndExtractFromUrlRequest
{
    Body = new ScrapeRequest { Url = "https://example.com" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ScrapeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetScrape402ErrorScrapeAndExtractFromUrl(out var payload))
    {
        // TODO: Handle 'payload' of type Scrape402ErrorScrapeAndExtractFromUrl
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ScrapeAndExtractFromUrlRequest](src/FirecrawlApi/Requests/Scraping/ScrapeAndExtractFromUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScrapeResponse](src/FirecrawlApi/Models/ScrapeResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ScrapeAndExtractFromUrlError](src/FirecrawlApi/Errors/ScrapeAndExtractFromUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ScrapeResponse, ScrapeAndExtractFromUrlError&gt;&gt; ScrapeAndExtractFromUrlAsResult(ScrapeAndExtractFromUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchScrapeResponseObj&gt; ScrapeAndExtractFromUrls(ScrapeAndExtractFromUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.ScrapeAndExtractFromUrls(new ScrapeAndExtractFromUrlsRequest
    {
        Body = new BatchScrapeRequest { Urls = ["https://example.com"] },
    });
    // TODO: Handle 'response' of type BatchScrapeResponseObj
}
catch (ApiException<ScrapeAndExtractFromUrlsError> ex)
{
    if (ex.Error.TryGetBatchScrape402ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type BatchScrape402ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.ScrapeAndExtractFromUrlsAsResult(new ScrapeAndExtractFromUrlsRequest
{
    Body = new BatchScrapeRequest { Urls = ["https://example.com"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchScrapeResponseObj
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBatchScrape402ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type BatchScrape402ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ScrapeAndExtractFromUrlsRequest](src/FirecrawlApi/Requests/Scraping/ScrapeAndExtractFromUrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchScrapeResponseObj](src/FirecrawlApi/Models/BatchScrapeResponseObj.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[ScrapeAndExtractFromUrlsError](src/FirecrawlApi/Errors/ScrapeAndExtractFromUrlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchScrapeResponseObj, ScrapeAndExtractFromUrlsError&gt;&gt; ScrapeAndExtractFromUrlsAsResult(ScrapeAndExtractFromUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuccessResponse&gt; StopInteractiveScrapeBrowserSession(StopInteractiveScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.StopInteractiveScrapeBrowserSession(
        new StopInteractiveScrapeBrowserSessionRequest { JobId = Guid.Parse("00000000-0000-0000-0000-000000000000") });
    // TODO: Handle 'response' of type SuccessResponse
}
catch (ApiException<StopInteractiveScrapeBrowserSessionError> ex)
{
    if (ex.Error.TryGetScrapeInteract403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ScrapeInteract403ErrorModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scraping.StopInteractiveScrapeBrowserSessionAsResult(
    new StopInteractiveScrapeBrowserSessionRequest { JobId = Guid.Parse("00000000-0000-0000-0000-000000000000") });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SuccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetScrapeInteract403ErrorModel(out var payload))
    {
        // TODO: Handle 'payload' of type ScrapeInteract403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopInteractiveScrapeBrowserSessionRequest](src/FirecrawlApi/Requests/Scraping/StopInteractiveScrapeBrowserSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuccessResponse](src/FirecrawlApi/Models/SuccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[StopInteractiveScrapeBrowserSessionError](src/FirecrawlApi/Errors/StopInteractiveScrapeBrowserSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SuccessResponse, StopInteractiveScrapeBrowserSessionError&gt;&gt; StopInteractiveScrapeBrowserSessionAsResult(StopInteractiveScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Search

> Source: [Search](src/FirecrawlApi/Api/Search.cs)

<details>
<summary><code>Task&lt;SearchResponse&gt; SearchAndScrape(SearchAndScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchAndScrape(new SearchAndScrapeRequest
    {
        Body = new SearchRequest { Query = "some example string" },
    });
    // TODO: Handle 'response' of type SearchResponse
}
catch (ApiException<SearchAndScrapeError> ex)
{
    if (ex.Error.TryGetSearch408ErrorSearchAndScrape(out var error))
    {
        // TODO: Handle 'error' of type Search408ErrorSearchAndScrape
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Search.SearchAndScrapeAsResult(new SearchAndScrapeRequest
{
    Body = new SearchRequest { Query = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSearch408ErrorSearchAndScrape(out var payload))
    {
        // TODO: Handle 'payload' of type Search408ErrorSearchAndScrape
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchAndScrapeRequest](src/FirecrawlApi/Requests/Search/SearchAndScrapeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchResponse](src/FirecrawlApi/Models/SearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[SearchAndScrapeError](src/FirecrawlApi/Errors/SearchAndScrapeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchResponse, SearchAndScrapeError&gt;&gt; SearchAndScrapeAsResult(SearchAndScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FeedbackResponse&gt; SubmitSearchFeedback(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SubmitSearchFeedback(new SubmitSearchFeedbackRequest
    {
        JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new SearchFeedbackRequest { Rating = Rating.Good },
    });
    // TODO: Handle 'response' of type FeedbackResponse
}
catch (ApiException<SubmitSearchFeedbackError> ex)
{
    if (ex.Error.TryGetFeedbackErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type FeedbackErrorResponse
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Search.SubmitSearchFeedbackAsResult(new SubmitSearchFeedbackRequest
{
    JobId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    Body = new SearchFeedbackRequest { Rating = Rating.Good },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FeedbackResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFeedbackErrorResponse(out var payload))
    {
        // TODO: Handle 'payload' of type FeedbackErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitSearchFeedbackRequest](src/FirecrawlApi/Requests/Search/SubmitSearchFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FeedbackResponse](src/FirecrawlApi/Models/FeedbackResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[SubmitSearchFeedbackError](src/FirecrawlApi/Errors/SubmitSearchFeedbackError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FeedbackResponse, SubmitSearchFeedbackError&gt;&gt; SubmitSearchFeedbackAsResult(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Support

> Source: [Support](src/FirecrawlApi/Api/Support.cs)

<details>
<summary><code>Task&lt;SupportAskResponse&gt; AskSupportAgent(AskSupportAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Diagnose Firecrawl job, account, and API usage issues with an AI support agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Support.AskSupportAgent(new AskSupportAgentRequest
    {
        Body = new SupportAskRequest { Question = "some example string" },
    });
    // TODO: Handle 'response' of type SupportAskResponse
}
catch (ApiException<AskSupportAgentError> ex)
{
    if (ex.Error.TryGetSupportProxyErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type SupportProxyErrorResponse
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Support.AskSupportAgentAsResult(new AskSupportAgentRequest
{
    Body = new SupportAskRequest { Question = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SupportAskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSupportProxyErrorResponse(out var payload))
    {
        // TODO: Handle 'payload' of type SupportProxyErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AskSupportAgentRequest](src/FirecrawlApi/Requests/Support/AskSupportAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SupportAskResponse](src/FirecrawlApi/Models/SupportAskResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[AskSupportAgentError](src/FirecrawlApi/Errors/AskSupportAgentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SupportAskResponse, AskSupportAgentError&gt;&gt; AskSupportAgentAsResult(AskSupportAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SupportDocsSearchResponse&gt; SearchSupportDocs(SearchSupportDocsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Answer Firecrawl documentation questions using the public docs corpus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Support.SearchSupportDocs(new SearchSupportDocsRequest
    {
        Body = new SupportDocsSearchRequest { Question = "some example string" },
    });
    // TODO: Handle 'response' of type SupportDocsSearchResponse
}
catch (ApiException<SearchSupportDocsError> ex)
{
    if (ex.Error.TryGetSupportProxyErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type SupportProxyErrorResponse
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Support.SearchSupportDocsAsResult(new SearchSupportDocsRequest
{
    Body = new SupportDocsSearchRequest { Question = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SupportDocsSearchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSupportProxyErrorResponse(out var payload))
    {
        // TODO: Handle 'payload' of type SupportProxyErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchSupportDocsRequest](src/FirecrawlApi/Requests/Support/SearchSupportDocsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SupportDocsSearchResponse](src/FirecrawlApi/Models/SupportDocsSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[SearchSupportDocsError](src/FirecrawlApi/Errors/SearchSupportDocsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SupportDocsSearchResponse, SearchSupportDocsError&gt;&gt; SearchSupportDocsAsResult(SearchSupportDocsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ThreatProtection

> Source: [ThreatProtection](src/FirecrawlApi/Api/ThreatProtection.cs)

<details>
<summary><code>Task&lt;TeamThreatProtectionResponse&gt; GetThreatProtection(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThreatProtection.GetThreatProtection();
    // TODO: Handle 'response' of type TeamThreatProtectionResponse
}
catch (ApiException<GetThreatProtectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ThreatProtection.GetThreatProtectionAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamThreatProtectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamThreatProtectionResponse](src/FirecrawlApi/Models/TeamThreatProtectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[GetThreatProtectionError](src/FirecrawlApi/Errors/GetThreatProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamThreatProtectionResponse, GetThreatProtectionError&gt;&gt; GetThreatProtectionAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TeamThreatProtectionResponse&gt; UpdateThreatProtection(UpdateThreatProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Full-document update. Unspecified fields reset to defaults. Enterprise feature, team admins only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThreatProtection.UpdateThreatProtection(new UpdateThreatProtectionRequest
    {
        Body = new TeamThreatProtectionRequest { Mode = ModeOff.Off },
    });
    // TODO: Handle 'response' of type TeamThreatProtectionResponse
}
catch (ApiException<UpdateThreatProtectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ThreatProtection.UpdateThreatProtectionAsResult(new UpdateThreatProtectionRequest
{
    Body = new TeamThreatProtectionRequest { Mode = ModeOff.Off },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TeamThreatProtectionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThreatProtectionRequest](src/FirecrawlApi/Requests/ThreatProtection/UpdateThreatProtectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamThreatProtectionResponse](src/FirecrawlApi/Models/TeamThreatProtectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/FirecrawlApi/Core/Exceptions/ApiException.cs)&lt;[UpdateThreatProtectionError](src/FirecrawlApi/Errors/UpdateThreatProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TeamThreatProtectionResponse, UpdateThreatProtectionError&gt;&gt; UpdateThreatProtectionAsResult(UpdateThreatProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

