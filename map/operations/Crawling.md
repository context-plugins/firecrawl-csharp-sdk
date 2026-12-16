<!-- Generated file — do not edit; regenerated with the SDK. -->

# Crawling — operations

Accessor: `client.Crawling` · Source: `src/FirecrawlApi/Api/Crawling.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelCrawl

- **Auth**: `options.BearerAuth`
- **Signature**: `CancelCrawl(CancelCrawlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlResponseCancelCrawl`
- **Result**: `Task<ApiResult<CrawlResponseCancelCrawl, CancelCrawlError>> CancelCrawlAsResult(CancelCrawlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelCrawlError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawl404ErrorCancelCrawl([NotNullWhen(true)] out Crawl404ErrorCancelCrawl? value)` [404] · `TryGetCrawl500ErrorModel([NotNullWhen(true)] out Crawl500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelCrawlRequest` | `src/FirecrawlApi/Requests/Crawling/CancelCrawlRequest.cs` |
| `CrawlResponseCancelCrawl` | `src/FirecrawlApi/Models/CrawlResponseCancelCrawl.cs` |
| `CancelCrawlError` | `src/FirecrawlApi/Errors/CancelCrawlError.cs` |
| `Crawl404ErrorCancelCrawl` | `src/FirecrawlApi/Models/Crawl404ErrorCancelCrawl.cs` |
| `Crawl500ErrorModel` | `src/FirecrawlApi/Models/Crawl500ErrorModel.cs` |

### CrawlParamsPreview

- **Auth**: `options.BearerAuth`
- **Signature**: `CrawlParamsPreview(CrawlParamsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CrawlParamsPreviewResponse`
- **Result**: `Task<ApiResult<CrawlParamsPreviewResponse, CrawlParamsPreviewError>> CrawlParamsPreviewAsResult(CrawlParamsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CrawlParamsPreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawlParamsPreview400ErrorCrawlParamsPreview([NotNullWhen(true)] out CrawlParamsPreview400ErrorCrawlParamsPreview? value)` [400] · `TryGetCrawlParamsPreview401ErrorCrawlParamsPreview([NotNullWhen(true)] out CrawlParamsPreview401ErrorCrawlParamsPreview? value)` [401] · `TryGetCrawlParamsPreview500ErrorCrawlParamsPreview([NotNullWhen(true)] out CrawlParamsPreview500ErrorCrawlParamsPreview? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CrawlParamsPreviewOperationRequest` | `src/FirecrawlApi/Requests/Crawling/CrawlParamsPreviewOperationRequest.cs` |
| `CrawlParamsPreviewRequest` | `src/FirecrawlApi/Models/CrawlParamsPreviewRequest.cs` |
| `CrawlParamsPreviewResponse` | `src/FirecrawlApi/Models/CrawlParamsPreviewResponse.cs` |
| `CrawlParamsPreviewError` | `src/FirecrawlApi/Errors/CrawlParamsPreviewError.cs` |
| `CrawlParamsPreview400ErrorCrawlParamsPreview` | `src/FirecrawlApi/Models/CrawlParamsPreview400ErrorCrawlParamsPreview.cs` |
| `CrawlParamsPreview401ErrorCrawlParamsPreview` | `src/FirecrawlApi/Models/CrawlParamsPreview401ErrorCrawlParamsPreview.cs` |
| `CrawlParamsPreview500ErrorCrawlParamsPreview` | `src/FirecrawlApi/Models/CrawlParamsPreview500ErrorCrawlParamsPreview.cs` |

### CrawlUrls

- **Auth**: `options.BearerAuth`
- **Signature**: `CrawlUrls(CrawlUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CrawlResponse`
- **Result**: `Task<ApiResult<CrawlResponse, CrawlUrlsError>> CrawlUrlsAsResult(CrawlUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CrawlUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawl402ErrorModel([NotNullWhen(true)] out Crawl402ErrorModel? value)` [402] · `TryGetCrawl429ErrorModel([NotNullWhen(true)] out Crawl429ErrorModel? value)` [429] · `TryGetCrawl500ErrorModel([NotNullWhen(true)] out Crawl500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CrawlUrlsRequest` | `src/FirecrawlApi/Requests/Crawling/CrawlUrlsRequest.cs` |
| `CrawlRequest` | `src/FirecrawlApi/Models/CrawlRequest.cs` |
| `CrawlResponse` | `src/FirecrawlApi/Models/CrawlResponse.cs` |
| `CrawlUrlsError` | `src/FirecrawlApi/Errors/CrawlUrlsError.cs` |
| `Crawl402ErrorModel` | `src/FirecrawlApi/Models/Crawl402ErrorModel.cs` |
| `Crawl429ErrorModel` | `src/FirecrawlApi/Models/Crawl429ErrorModel.cs` |
| `Crawl500ErrorModel` | `src/FirecrawlApi/Models/Crawl500ErrorModel.cs` |

### GetActiveCrawls

- **Auth**: `options.BearerAuth`
- **Signature**: `GetActiveCrawls(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CrawlActiveResponse`
- **Result**: `Task<ApiResult<CrawlActiveResponse, GetActiveCrawlsError>> GetActiveCrawlsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetActiveCrawlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawlActive402ErrorGetActiveCrawls([NotNullWhen(true)] out CrawlActive402ErrorGetActiveCrawls? value)` [402] · `TryGetCrawlActive429ErrorGetActiveCrawls([NotNullWhen(true)] out CrawlActive429ErrorGetActiveCrawls? value)` [429] · `TryGetCrawlActive500ErrorGetActiveCrawls([NotNullWhen(true)] out CrawlActive500ErrorGetActiveCrawls? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CrawlActiveResponse` | `src/FirecrawlApi/Models/CrawlActiveResponse.cs` |
| `GetActiveCrawlsError` | `src/FirecrawlApi/Errors/GetActiveCrawlsError.cs` |
| `CrawlActive402ErrorGetActiveCrawls` | `src/FirecrawlApi/Models/CrawlActive402ErrorGetActiveCrawls.cs` |
| `CrawlActive429ErrorGetActiveCrawls` | `src/FirecrawlApi/Models/CrawlActive429ErrorGetActiveCrawls.cs` |
| `CrawlActive500ErrorGetActiveCrawls` | `src/FirecrawlApi/Models/CrawlActive500ErrorGetActiveCrawls.cs` |

### GetCrawlErrors

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCrawlErrors(GetCrawlErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlErrorsResponseObj`
- **Result**: `Task<ApiResult<CrawlErrorsResponseObj, GetCrawlErrorsError>> GetCrawlErrorsAsResult(GetCrawlErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCrawlErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawlErrors402ErrorGetCrawlErrors([NotNullWhen(true)] out CrawlErrors402ErrorGetCrawlErrors? value)` [402] · `TryGetCrawlErrors429ErrorGetCrawlErrors([NotNullWhen(true)] out CrawlErrors429ErrorGetCrawlErrors? value)` [429] · `TryGetCrawlErrors500ErrorGetCrawlErrors([NotNullWhen(true)] out CrawlErrors500ErrorGetCrawlErrors? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrawlErrorsRequest` | `src/FirecrawlApi/Requests/Crawling/GetCrawlErrorsRequest.cs` |
| `CrawlErrorsResponseObj` | `src/FirecrawlApi/Models/CrawlErrorsResponseObj.cs` |
| `GetCrawlErrorsError` | `src/FirecrawlApi/Errors/GetCrawlErrorsError.cs` |
| `CrawlErrors402ErrorGetCrawlErrors` | `src/FirecrawlApi/Models/CrawlErrors402ErrorGetCrawlErrors.cs` |
| `CrawlErrors429ErrorGetCrawlErrors` | `src/FirecrawlApi/Models/CrawlErrors429ErrorGetCrawlErrors.cs` |
| `CrawlErrors500ErrorGetCrawlErrors` | `src/FirecrawlApi/Models/CrawlErrors500ErrorGetCrawlErrors.cs` |

### GetCrawlStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCrawlStatus(GetCrawlStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlStatusResponseObj`
- **Result**: `Task<ApiResult<CrawlStatusResponseObj, GetCrawlStatusError>> GetCrawlStatusAsResult(GetCrawlStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCrawlStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetCrawl402ErrorModel([NotNullWhen(true)] out Crawl402ErrorModel? value)` [402] · `TryGetCrawl429ErrorModel([NotNullWhen(true)] out Crawl429ErrorModel? value)` [429] · `TryGetCrawl500ErrorModel([NotNullWhen(true)] out Crawl500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrawlStatusRequest` | `src/FirecrawlApi/Requests/Crawling/GetCrawlStatusRequest.cs` |
| `CrawlStatusResponseObj` | `src/FirecrawlApi/Models/CrawlStatusResponseObj.cs` |
| `GetCrawlStatusError` | `src/FirecrawlApi/Errors/GetCrawlStatusError.cs` |
| `Crawl402ErrorModel` | `src/FirecrawlApi/Models/Crawl402ErrorModel.cs` |
| `Crawl429ErrorModel` | `src/FirecrawlApi/Models/Crawl429ErrorModel.cs` |
| `Crawl500ErrorModel` | `src/FirecrawlApi/Models/Crawl500ErrorModel.cs` |

