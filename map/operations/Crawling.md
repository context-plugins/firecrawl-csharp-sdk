<!-- Generated file — do not edit; regenerated with the SDK. -->

# Crawling — operations

Accessor: `client.Crawling` · Source: `src/FirecrawlApi/Api/Crawling.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelCrawl

- **Auth**: `options.BearerAuth`
- **Signature**: `CancelCrawl(CancelCrawlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlResponse1`
- **Error**: `ApiException<CancelCrawlError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawl404Error1(out Crawl404Error1)` [404] · `TryGetCrawl500Error1(out Crawl500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CancelCrawlRequest` | `src/FirecrawlApi/Requests/Crawling/CancelCrawlRequest.cs` |
| `CrawlResponse1` | `src/FirecrawlApi/Models/CrawlResponse1.cs` |
| `CancelCrawlError` | `src/FirecrawlApi/Errors/CancelCrawlError.cs` |
| `Crawl404Error1` | `src/FirecrawlApi/Models/Crawl404Error1.cs` |
| `Crawl500Error1` | `src/FirecrawlApi/Models/Crawl500Error1.cs` |

### CrawlParamsPreview

- **Auth**: `options.BearerAuth`
- **Signature**: `CrawlParamsPreview(CrawlParamsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CrawlParamsPreviewResponse`
- **Error**: `ApiException<CrawlParamsPreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawlParamsPreview400Error1(out CrawlParamsPreview400Error1)` [400] · `TryGetCrawlParamsPreview401Error1(out CrawlParamsPreview401Error1)` [401] · `TryGetCrawlParamsPreview500Error1(out CrawlParamsPreview500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CrawlParamsPreviewOperationRequest` | `src/FirecrawlApi/Requests/Crawling/CrawlParamsPreviewOperationRequest.cs` |
| `CrawlParamsPreviewRequest` | `src/FirecrawlApi/Models/CrawlParamsPreviewRequest.cs` |
| `CrawlParamsPreviewResponse` | `src/FirecrawlApi/Models/CrawlParamsPreviewResponse.cs` |
| `CrawlParamsPreviewError` | `src/FirecrawlApi/Errors/CrawlParamsPreviewError.cs` |
| `CrawlParamsPreview400Error1` | `src/FirecrawlApi/Models/CrawlParamsPreview400Error1.cs` |
| `CrawlParamsPreview401Error1` | `src/FirecrawlApi/Models/CrawlParamsPreview401Error1.cs` |
| `CrawlParamsPreview500Error1` | `src/FirecrawlApi/Models/CrawlParamsPreview500Error1.cs` |

### CrawlUrls

- **Auth**: `options.BearerAuth`
- **Signature**: `CrawlUrls(CrawlUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CrawlResponse`
- **Error**: `ApiException<CrawlUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawl402Error1(out Crawl402Error1)` [402] · `TryGetCrawl429Error1(out Crawl429Error1)` [429] · `TryGetCrawl500Error1(out Crawl500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CrawlUrlsRequest` | `src/FirecrawlApi/Requests/Crawling/CrawlUrlsRequest.cs` |
| `CrawlRequest` | `src/FirecrawlApi/Models/CrawlRequest.cs` |
| `CrawlResponse` | `src/FirecrawlApi/Models/CrawlResponse.cs` |
| `CrawlUrlsError` | `src/FirecrawlApi/Errors/CrawlUrlsError.cs` |
| `Crawl402Error1` | `src/FirecrawlApi/Models/Crawl402Error1.cs` |
| `Crawl429Error1` | `src/FirecrawlApi/Models/Crawl429Error1.cs` |
| `Crawl500Error1` | `src/FirecrawlApi/Models/Crawl500Error1.cs` |

### GetActiveCrawls

- **Auth**: `options.BearerAuth`
- **Signature**: `GetActiveCrawls(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CrawlActiveResponse`
- **Error**: `ApiException<GetActiveCrawlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawlActive402Error1(out CrawlActive402Error1)` [402] · `TryGetCrawlActive429Error1(out CrawlActive429Error1)` [429] · `TryGetCrawlActive500Error1(out CrawlActive500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CrawlActiveResponse` | `src/FirecrawlApi/Models/CrawlActiveResponse.cs` |
| `GetActiveCrawlsError` | `src/FirecrawlApi/Errors/GetActiveCrawlsError.cs` |
| `CrawlActive402Error1` | `src/FirecrawlApi/Models/CrawlActive402Error1.cs` |
| `CrawlActive429Error1` | `src/FirecrawlApi/Models/CrawlActive429Error1.cs` |
| `CrawlActive500Error1` | `src/FirecrawlApi/Models/CrawlActive500Error1.cs` |

### GetCrawlErrors

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCrawlErrors(GetCrawlErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlErrorsResponseObj`
- **Error**: `ApiException<GetCrawlErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawlErrors402Error1(out CrawlErrors402Error1)` [402] · `TryGetCrawlErrors429Error1(out CrawlErrors429Error1)` [429] · `TryGetCrawlErrors500Error1(out CrawlErrors500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrawlErrorsRequest` | `src/FirecrawlApi/Requests/Crawling/GetCrawlErrorsRequest.cs` |
| `CrawlErrorsResponseObj` | `src/FirecrawlApi/Models/CrawlErrorsResponseObj.cs` |
| `GetCrawlErrorsError` | `src/FirecrawlApi/Errors/GetCrawlErrorsError.cs` |
| `CrawlErrors402Error1` | `src/FirecrawlApi/Models/CrawlErrors402Error1.cs` |
| `CrawlErrors429Error1` | `src/FirecrawlApi/Models/CrawlErrors429Error1.cs` |
| `CrawlErrors500Error1` | `src/FirecrawlApi/Models/CrawlErrors500Error1.cs` |

### GetCrawlStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCrawlStatus(GetCrawlStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlStatusResponseObj`
- **Error**: `ApiException<GetCrawlStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawl402Error1(out Crawl402Error1)` [402] · `TryGetCrawl429Error1(out Crawl429Error1)` [429] · `TryGetCrawl500Error1(out Crawl500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrawlStatusRequest` | `src/FirecrawlApi/Requests/Crawling/GetCrawlStatusRequest.cs` |
| `CrawlStatusResponseObj` | `src/FirecrawlApi/Models/CrawlStatusResponseObj.cs` |
| `GetCrawlStatusError` | `src/FirecrawlApi/Errors/GetCrawlStatusError.cs` |
| `Crawl402Error1` | `src/FirecrawlApi/Models/Crawl402Error1.cs` |
| `Crawl429Error1` | `src/FirecrawlApi/Models/Crawl429Error1.cs` |
| `Crawl500Error1` | `src/FirecrawlApi/Models/Crawl500Error1.cs` |

