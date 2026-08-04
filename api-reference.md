# Reference

> Source: [FirecrawlApiClient](FirecrawlApiClient.cs)

## Billing

> Source: [Billing](Api/Billing.cs)

<details>
<summary><code>Task&lt;TeamCreditUsageResponse&gt; GetCreditUsage(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
catch (SdkException<GetCreditUsageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetCreditUsageError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamCreditUsageResponse](Models/TeamCreditUsageResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetCreditUsageError](Errors/GetCreditUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TeamTokenUsageResponse&gt; GetTokenUsage(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
catch (SdkException<GetTokenUsageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetTokenUsageError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TeamTokenUsageResponse](Models/TeamTokenUsageResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetTokenUsageError](Errors/GetTokenUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Crawling

> Source: [Crawling](Api/Crawling.cs)

<details>
<summary><code>Task&lt;CrawlResponse1&gt; CancelCrawl(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.CancelCrawl(id);
    // TODO: Handle 'response' of type CrawlResponse1
}
catch (SdkException<CancelCrawlError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CancelCrawlError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the crawl job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlResponse1](Models/CrawlResponse1.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CancelCrawlError](Errors/CancelCrawlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlResponse&gt; CrawlUrls(CrawlRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.CrawlUrls(body);
    // TODO: Handle 'response' of type CrawlResponse
}
catch (SdkException<CrawlUrlsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CrawlUrlsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[CrawlRequest](Models/CrawlRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlResponse](Models/CrawlResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CrawlUrlsError](Errors/CrawlUrlsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlActiveResponse&gt; GetActiveCrawls(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
catch (SdkException<GetActiveCrawlsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetActiveCrawlsError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlActiveResponse](Models/CrawlActiveResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetActiveCrawlsError](Errors/GetActiveCrawlsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlErrorsResponseObj&gt; GetCrawlErrors(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.GetCrawlErrors(id);
    // TODO: Handle 'response' of type CrawlErrorsResponseObj
}
catch (SdkException<GetCrawlErrorsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetCrawlErrorsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the crawl job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlErrorsResponseObj](Models/CrawlErrorsResponseObj.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetCrawlErrorsError](Errors/GetCrawlErrorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlStatusResponseObj&gt; GetCrawlStatus(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crawling.GetCrawlStatus(id);
    // TODO: Handle 'response' of type CrawlStatusResponseObj
}
catch (SdkException<GetCrawlStatusError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetCrawlStatusError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the crawl job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlStatusResponseObj](Models/CrawlStatusResponseObj.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetCrawlStatusError](Errors/GetCrawlStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Extraction

> Source: [Extraction](Api/Extraction.cs)

<details>
<summary><code>Task&lt;ExtractResponse&gt; ExtractData(ExtractRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Extraction.ExtractData(body);
    // TODO: Handle 'response' of type ExtractResponse
}
catch (SdkException<ExtractDataError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ExtractDataError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[ExtractRequest](Models/ExtractRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExtractResponse](Models/ExtractResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ExtractDataError](Errors/ExtractDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExtractStatusResponse&gt; GetExtractStatus(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Extraction.GetExtractStatus(id);
    // TODO: Handle 'response' of type ExtractStatusResponse
}
catch (SdkException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the extract job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExtractStatusResponse](Models/ExtractStatusResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RawError](Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Feedback

> Source: [Feedback](Api/Feedback.cs)

<details>
<summary><code>Task&lt;FeedbackResponse&gt; SubmitEndpointFeedback(EndpointFeedbackRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Feedback.SubmitEndpointFeedback(body);
    // TODO: Handle 'response' of type FeedbackResponse
}
catch (SdkException<SubmitEndpointFeedbackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SubmitEndpointFeedbackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[EndpointFeedbackRequest](Models/EndpointFeedbackRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FeedbackResponse](Models/FeedbackResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SubmitEndpointFeedbackError](Errors/SubmitEndpointFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FeedbackResponse&gt; SubmitSearchFeedback(Guid jobId, SearchFeedbackRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Feedback.SubmitSearchFeedback(jobId, body);
    // TODO: Handle 'response' of type FeedbackResponse
}
catch (SdkException<SubmitSearchFeedbackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SubmitSearchFeedbackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>jobId</code> | <code>Guid</code> | Search job id returned by /search. |
| <code>body</code> | <code>[SearchFeedbackRequest](Models/SearchFeedbackRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FeedbackResponse](Models/FeedbackResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SubmitSearchFeedbackError](Errors/SubmitSearchFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LlmsTxt

> Source: [LlmsTxt](Api/LlmsTxt.cs)

<details>
<summary><code>Task&lt;LlmstxtResponse&gt; GenerateLlmsTxt(LlmstxtRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LlmsTxt.GenerateLlmsTxt(body);
    // TODO: Handle 'response' of type LlmstxtResponse
}
catch (SdkException<GenerateLlmsTxtError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GenerateLlmsTxtError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[LlmstxtRequest](Models/LlmstxtRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LlmstxtResponse](Models/LlmstxtResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GenerateLlmsTxtError](Errors/GenerateLlmsTxtError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LlmstxtResponse1&gt; GetLlmsTxtStatus(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LlmsTxt.GetLlmsTxtStatus(id);
    // TODO: Handle 'response' of type LlmstxtResponse1
}
catch (SdkException<GetLlmsTxtStatusError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetLlmsTxtStatusError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the LLMs.txt generation job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LlmstxtResponse1](Models/LlmstxtResponse1.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetLlmsTxtStatusError](Errors/GetLlmsTxtStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mapping

> Source: [Mapping](Api/Mapping.cs)

<details>
<summary><code>Task&lt;MapResponse&gt; MapUrls(MapRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mapping.MapUrls(body);
    // TODO: Handle 'response' of type MapResponse
}
catch (SdkException<MapUrlsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type MapUrlsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[MapRequest](Models/MapRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MapResponse](Models/MapResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[MapUrlsError](Errors/MapUrlsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Research

> Source: [Research](Api/Research.cs)

<details>
<summary><code>Task&lt;DeepResearchResponse1&gt; GetDeepResearchStatus(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Research.GetDeepResearchStatus(id);
    // TODO: Handle 'response' of type DeepResearchResponse1
}
catch (SdkException<GetDeepResearchStatusError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetDeepResearchStatusError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the research job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeepResearchResponse1](Models/DeepResearchResponse1.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetDeepResearchStatusError](Errors/GetDeepResearchStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeepResearchResponse&gt; StartDeepResearch(DeepResearchRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Research.StartDeepResearch(body);
    // TODO: Handle 'response' of type DeepResearchResponse
}
catch (SdkException<StartDeepResearchError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type StartDeepResearchError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[DeepResearchRequest](Models/DeepResearchRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeepResearchResponse](Models/DeepResearchResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[StartDeepResearchError](Errors/StartDeepResearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scraping

> Source: [Scraping](Api/Scraping.cs)

<details>
<summary><code>Task&lt;BatchScrapeResponse&gt; CancelBatchScrape(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.CancelBatchScrape(id);
    // TODO: Handle 'response' of type BatchScrapeResponse
}
catch (SdkException<CancelBatchScrapeError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CancelBatchScrapeError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the batch scrape job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchScrapeResponse](Models/BatchScrapeResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CancelBatchScrapeError](Errors/CancelBatchScrapeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrawlErrorsResponseObj&gt; GetBatchScrapeErrors(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.GetBatchScrapeErrors(id);
    // TODO: Handle 'response' of type CrawlErrorsResponseObj
}
catch (SdkException<GetBatchScrapeErrorsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetBatchScrapeErrorsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the batch scrape job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrawlErrorsResponseObj](Models/CrawlErrorsResponseObj.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetBatchScrapeErrorsError](Errors/GetBatchScrapeErrorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchScrapeStatusResponseObj&gt; GetBatchScrapeStatus(Guid id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.GetBatchScrapeStatus(id);
    // TODO: Handle 'response' of type BatchScrapeStatusResponseObj
}
catch (SdkException<GetBatchScrapeStatusError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetBatchScrapeStatusError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>Guid</code> | The ID of the batch scrape job |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchScrapeStatusResponseObj](Models/BatchScrapeStatusResponseObj.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetBatchScrapeStatusError](Errors/GetBatchScrapeStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScrapeResponse&gt; ScrapeAndExtractFromUrl(ScrapeRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.ScrapeAndExtractFromUrl(body);
    // TODO: Handle 'response' of type ScrapeResponse
}
catch (SdkException<ScrapeAndExtractFromUrlError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ScrapeAndExtractFromUrlError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[ScrapeRequest](Models/ScrapeRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScrapeResponse](Models/ScrapeResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ScrapeAndExtractFromUrlError](Errors/ScrapeAndExtractFromUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchScrapeResponseObj&gt; ScrapeAndExtractFromUrls(BatchScrapeRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scraping.ScrapeAndExtractFromUrls(body);
    // TODO: Handle 'response' of type BatchScrapeResponseObj
}
catch (SdkException<ScrapeAndExtractFromUrlsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ScrapeAndExtractFromUrlsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[BatchScrapeRequest](Models/BatchScrapeRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchScrapeResponseObj](Models/BatchScrapeResponseObj.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ScrapeAndExtractFromUrlsError](Errors/ScrapeAndExtractFromUrlsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Search

> Source: [Search](Api/Search.cs)

<details>
<summary><code>Task&lt;SearchResponse&gt; SearchAndScrape(SearchRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchAndScrape(body);
    // TODO: Handle 'response' of type SearchResponse
}
catch (SdkException<SearchAndScrapeError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SearchAndScrapeError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[SearchRequest](Models/SearchRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchResponse](Models/SearchResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SearchAndScrapeError](Errors/SearchAndScrapeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FeedbackResponse&gt; SubmitSearchFeedback(Guid jobId, SearchFeedbackRequest body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SubmitSearchFeedback(jobId, body);
    // TODO: Handle 'response' of type FeedbackResponse
}
catch (SdkException<SubmitSearchFeedbackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SubmitSearchFeedbackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>jobId</code> | <code>Guid</code> | Search job id returned by /search. |
| <code>body</code> | <code>[SearchFeedbackRequest](Models/SearchFeedbackRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FeedbackResponse](Models/FeedbackResponse.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SubmitSearchFeedbackError](Errors/SubmitSearchFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

