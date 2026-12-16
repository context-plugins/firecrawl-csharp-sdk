<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scraping — operations

Accessor: `client.Scraping` · Source: `src/FirecrawlApi/Api/Scraping.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelBatchScrape

- **Auth**: `options.BearerAuth`
- **Signature**: `CancelBatchScrape(CancelBatchScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BatchScrapeResponse`
- **Result**: `Task<ApiResult<BatchScrapeResponse, CancelBatchScrapeError>> CancelBatchScrapeAsResult(CancelBatchScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelBatchScrapeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrape404ErrorCancelBatchScrape([NotNullWhen(true)] out BatchScrape404ErrorCancelBatchScrape? value)` [404] · `TryGetBatchScrape500ErrorModel([NotNullWhen(true)] out BatchScrape500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelBatchScrapeRequest` | `src/FirecrawlApi/Requests/Scraping/CancelBatchScrapeRequest.cs` |
| `BatchScrapeResponse` | `src/FirecrawlApi/Models/BatchScrapeResponse.cs` |
| `CancelBatchScrapeError` | `src/FirecrawlApi/Errors/CancelBatchScrapeError.cs` |
| `BatchScrape404ErrorCancelBatchScrape` | `src/FirecrawlApi/Models/BatchScrape404ErrorCancelBatchScrape.cs` |
| `BatchScrape500ErrorModel` | `src/FirecrawlApi/Models/BatchScrape500ErrorModel.cs` |

### GetBatchScrapeErrors

- **Auth**: `options.BearerAuth`
- **Signature**: `GetBatchScrapeErrors(GetBatchScrapeErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlErrorsResponseObj`
- **Result**: `Task<ApiResult<CrawlErrorsResponseObj, GetBatchScrapeErrorsError>> GetBatchScrapeErrorsAsResult(GetBatchScrapeErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBatchScrapeErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrapeErrors402ErrorGetBatchScrapeErrors([NotNullWhen(true)] out BatchScrapeErrors402ErrorGetBatchScrapeErrors? value)` [402] · `TryGetBatchScrapeErrors429ErrorGetBatchScrapeErrors([NotNullWhen(true)] out BatchScrapeErrors429ErrorGetBatchScrapeErrors? value)` [429] · `TryGetBatchScrapeErrors500ErrorGetBatchScrapeErrors([NotNullWhen(true)] out BatchScrapeErrors500ErrorGetBatchScrapeErrors? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchScrapeErrorsRequest` | `src/FirecrawlApi/Requests/Scraping/GetBatchScrapeErrorsRequest.cs` |
| `CrawlErrorsResponseObj` | `src/FirecrawlApi/Models/CrawlErrorsResponseObj.cs` |
| `GetBatchScrapeErrorsError` | `src/FirecrawlApi/Errors/GetBatchScrapeErrorsError.cs` |
| `BatchScrapeErrors402ErrorGetBatchScrapeErrors` | `src/FirecrawlApi/Models/BatchScrapeErrors402ErrorGetBatchScrapeErrors.cs` |
| `BatchScrapeErrors429ErrorGetBatchScrapeErrors` | `src/FirecrawlApi/Models/BatchScrapeErrors429ErrorGetBatchScrapeErrors.cs` |
| `BatchScrapeErrors500ErrorGetBatchScrapeErrors` | `src/FirecrawlApi/Models/BatchScrapeErrors500ErrorGetBatchScrapeErrors.cs` |

### GetBatchScrapeStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetBatchScrapeStatus(GetBatchScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BatchScrapeStatusResponseObj`
- **Result**: `Task<ApiResult<BatchScrapeStatusResponseObj, GetBatchScrapeStatusError>> GetBatchScrapeStatusAsResult(GetBatchScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBatchScrapeStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrape402ErrorModel([NotNullWhen(true)] out BatchScrape402ErrorModel? value)` [402] · `TryGetBatchScrape429ErrorModel([NotNullWhen(true)] out BatchScrape429ErrorModel? value)` [429] · `TryGetBatchScrape500ErrorModel([NotNullWhen(true)] out BatchScrape500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchScrapeStatusRequest` | `src/FirecrawlApi/Requests/Scraping/GetBatchScrapeStatusRequest.cs` |
| `BatchScrapeStatusResponseObj` | `src/FirecrawlApi/Models/BatchScrapeStatusResponseObj.cs` |
| `GetBatchScrapeStatusError` | `src/FirecrawlApi/Errors/GetBatchScrapeStatusError.cs` |
| `BatchScrape402ErrorModel` | `src/FirecrawlApi/Models/BatchScrape402ErrorModel.cs` |
| `BatchScrape429ErrorModel` | `src/FirecrawlApi/Models/BatchScrape429ErrorModel.cs` |
| `BatchScrape500ErrorModel` | `src/FirecrawlApi/Models/BatchScrape500ErrorModel.cs` |

### GetScrapeStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetScrapeStatus(GetScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `ScrapeResponse`
- **Result**: `Task<ApiResult<ScrapeResponse, GetScrapeStatusError>> GetScrapeStatusAsResult(GetScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScrapeStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrape402ErrorGetScrapeStatusModel([NotNullWhen(true)] out Scrape402ErrorGetScrapeStatusModel? value)` [402] · `TryGetScrape429ErrorGetScrapeStatusModel([NotNullWhen(true)] out Scrape429ErrorGetScrapeStatusModel? value)` [429] · `TryGetScrape500ErrorGetScrapeStatusModel([NotNullWhen(true)] out Scrape500ErrorGetScrapeStatusModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScrapeStatusRequest` | `src/FirecrawlApi/Requests/Scraping/GetScrapeStatusRequest.cs` |
| `ScrapeResponse` | `src/FirecrawlApi/Models/ScrapeResponse.cs` |
| `GetScrapeStatusError` | `src/FirecrawlApi/Errors/GetScrapeStatusError.cs` |
| `Scrape402ErrorGetScrapeStatusModel` | `src/FirecrawlApi/Models/Scrape402ErrorGetScrapeStatusModel.cs` |
| `Scrape429ErrorGetScrapeStatusModel` | `src/FirecrawlApi/Models/Scrape429ErrorGetScrapeStatusModel.cs` |
| `Scrape500ErrorGetScrapeStatusModel` | `src/FirecrawlApi/Models/Scrape500ErrorGetScrapeStatusModel.cs` |

### InteractWithScrapeBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `InteractWithScrapeBrowserSession(InteractWithScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Returns**: `ScrapeInteractResponse`
- **Result**: `Task<ApiResult<ScrapeInteractResponse, InteractWithScrapeBrowserSessionError>> InteractWithScrapeBrowserSessionAsResult(InteractWithScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InteractWithScrapeBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrapeInteract400ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract400ErrorInteractWithScrapeBrowserSession? value)` [400] · `TryGetScrapeInteract402ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract402ErrorInteractWithScrapeBrowserSession? value)` [402] · `TryGetScrapeInteract403ErrorModel([NotNullWhen(true)] out ScrapeInteract403ErrorModel? value)` [403] · `TryGetScrapeInteract404ErrorModel([NotNullWhen(true)] out ScrapeInteract404ErrorModel? value)` [404] · `TryGetScrapeInteract409ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract409ErrorInteractWithScrapeBrowserSession? value)` [409] · `TryGetScrapeInteract410ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract410ErrorInteractWithScrapeBrowserSession? value)` [410] · `TryGetScrapeInteract429ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract429ErrorInteractWithScrapeBrowserSession? value)` [429] · `TryGetScrapeInteract502ErrorInteractWithScrapeBrowserSession([NotNullWhen(true)] out ScrapeInteract502ErrorInteractWithScrapeBrowserSession? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InteractWithScrapeBrowserSessionRequest` | `src/FirecrawlApi/Requests/Scraping/InteractWithScrapeBrowserSessionRequest.cs` |
| `ScrapeInteractRequest` | `src/FirecrawlApi/Models/ScrapeInteractRequest.cs` |
| `ScrapeInteractResponse` | `src/FirecrawlApi/Models/ScrapeInteractResponse.cs` |
| `InteractWithScrapeBrowserSessionError` | `src/FirecrawlApi/Errors/InteractWithScrapeBrowserSessionError.cs` |
| `ScrapeInteract400ErrorInteractWithScrapeBrowserSession` | `src/FirecrawlApi/Models/ScrapeInteract400ErrorInteractWithScrapeBrowserSession.cs` |
| `ScrapeInteract402ErrorInteractWithScrapeBrowserSession` | `src/FirecrawlApi/Models/ScrapeInteract402ErrorInteractWithScrapeBrowserSession.cs` |
| `ScrapeInteract403ErrorModel` | `src/FirecrawlApi/Models/ScrapeInteract403ErrorModel.cs` |
| `ScrapeInteract404ErrorModel` | `src/FirecrawlApi/Models/ScrapeInteract404ErrorModel.cs` |
| `ScrapeInteract409ErrorInteractWithScrapeBrowserSession` | `src/FirecrawlApi/Models/ScrapeInteract409ErrorInteractWithScrapeBrowserSession.cs` |
| `ScrapeInteract410ErrorInteractWithScrapeBrowserSession` | `src/FirecrawlApi/Models/ScrapeInteract410ErrorInteractWithScrapeBrowserSession.cs` |
| `ScrapeInteract429ErrorInteractWithScrapeBrowserSession` | `src/FirecrawlApi/Models/ScrapeInteract429ErrorInteractWithScrapeBrowserSession.cs` |
| `ScrapeInteract502ErrorInteractWithScrapeBrowserSession` | `src/FirecrawlApi/Models/ScrapeInteract502ErrorInteractWithScrapeBrowserSession.cs` |

### ParseFile

- **Auth**: `options.BearerAuth`
- **Signature**: `ParseFile(ParseFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `File`
- **Returns**: `ScrapeResponse`
- **Result**: `Task<ApiResult<ScrapeResponse, ParseFileError>> ParseFileAsResult(ParseFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ParseFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetParse400ErrorParseFile([NotNullWhen(true)] out Parse400ErrorParseFile? value)` [400] · `TryGetParse402ErrorParseFile([NotNullWhen(true)] out Parse402ErrorParseFile? value)` [402] · `TryGetParse429ErrorParseFile([NotNullWhen(true)] out Parse429ErrorParseFile? value)` [429] · `TryGetParse500ErrorParseFile([NotNullWhen(true)] out Parse500ErrorParseFile? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ParseFileRequest` | `src/FirecrawlApi/Requests/Scraping/ParseFileRequest.cs` |
| `ParseOptions` | `src/FirecrawlApi/Models/ParseOptions.cs` |
| `ScrapeResponse` | `src/FirecrawlApi/Models/ScrapeResponse.cs` |
| `ParseFileError` | `src/FirecrawlApi/Errors/ParseFileError.cs` |
| `Parse400ErrorParseFile` | `src/FirecrawlApi/Models/Parse400ErrorParseFile.cs` |
| `Parse402ErrorParseFile` | `src/FirecrawlApi/Models/Parse402ErrorParseFile.cs` |
| `Parse429ErrorParseFile` | `src/FirecrawlApi/Models/Parse429ErrorParseFile.cs` |
| `Parse500ErrorParseFile` | `src/FirecrawlApi/Models/Parse500ErrorParseFile.cs` |

### ScrapeAndExtractFromUrl

- **Auth**: `options.BearerAuth`
- **Signature**: `ScrapeAndExtractFromUrl(ScrapeAndExtractFromUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ScrapeResponse`
- **Result**: `Task<ApiResult<ScrapeResponse, ScrapeAndExtractFromUrlError>> ScrapeAndExtractFromUrlAsResult(ScrapeAndExtractFromUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ScrapeAndExtractFromUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrape402ErrorScrapeAndExtractFromUrl([NotNullWhen(true)] out Scrape402ErrorScrapeAndExtractFromUrl? value)` [402] · `TryGetScrape429ErrorScrapeAndExtractFromUrl([NotNullWhen(true)] out Scrape429ErrorScrapeAndExtractFromUrl? value)` [429] · `TryGetScrape500ErrorScrapeAndExtractFromUrl([NotNullWhen(true)] out Scrape500ErrorScrapeAndExtractFromUrl? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScrapeAndExtractFromUrlRequest` | `src/FirecrawlApi/Requests/Scraping/ScrapeAndExtractFromUrlRequest.cs` |
| `ScrapeRequest` | `src/FirecrawlApi/Models/ScrapeRequest.cs` |
| `ScrapeResponse` | `src/FirecrawlApi/Models/ScrapeResponse.cs` |
| `ScrapeAndExtractFromUrlError` | `src/FirecrawlApi/Errors/ScrapeAndExtractFromUrlError.cs` |
| `Scrape402ErrorScrapeAndExtractFromUrl` | `src/FirecrawlApi/Models/Scrape402ErrorScrapeAndExtractFromUrl.cs` |
| `Scrape429ErrorScrapeAndExtractFromUrl` | `src/FirecrawlApi/Models/Scrape429ErrorScrapeAndExtractFromUrl.cs` |
| `Scrape500ErrorScrapeAndExtractFromUrl` | `src/FirecrawlApi/Models/Scrape500ErrorScrapeAndExtractFromUrl.cs` |

### ScrapeAndExtractFromUrls

- **Auth**: `options.BearerAuth`
- **Signature**: `ScrapeAndExtractFromUrls(ScrapeAndExtractFromUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BatchScrapeResponseObj`
- **Result**: `Task<ApiResult<BatchScrapeResponseObj, ScrapeAndExtractFromUrlsError>> ScrapeAndExtractFromUrlsAsResult(ScrapeAndExtractFromUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ScrapeAndExtractFromUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrape402ErrorModel([NotNullWhen(true)] out BatchScrape402ErrorModel? value)` [402] · `TryGetBatchScrape429ErrorModel([NotNullWhen(true)] out BatchScrape429ErrorModel? value)` [429] · `TryGetBatchScrape500ErrorModel([NotNullWhen(true)] out BatchScrape500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScrapeAndExtractFromUrlsRequest` | `src/FirecrawlApi/Requests/Scraping/ScrapeAndExtractFromUrlsRequest.cs` |
| `BatchScrapeRequest` | `src/FirecrawlApi/Models/BatchScrapeRequest.cs` |
| `BatchScrapeResponseObj` | `src/FirecrawlApi/Models/BatchScrapeResponseObj.cs` |
| `ScrapeAndExtractFromUrlsError` | `src/FirecrawlApi/Errors/ScrapeAndExtractFromUrlsError.cs` |
| `BatchScrape402ErrorModel` | `src/FirecrawlApi/Models/BatchScrape402ErrorModel.cs` |
| `BatchScrape429ErrorModel` | `src/FirecrawlApi/Models/BatchScrape429ErrorModel.cs` |
| `BatchScrape500ErrorModel` | `src/FirecrawlApi/Models/BatchScrape500ErrorModel.cs` |

### StopInteractiveScrapeBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `StopInteractiveScrapeBrowserSession(StopInteractiveScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, StopInteractiveScrapeBrowserSessionError>> StopInteractiveScrapeBrowserSessionAsResult(StopInteractiveScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopInteractiveScrapeBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrapeInteract403ErrorModel([NotNullWhen(true)] out ScrapeInteract403ErrorModel? value)` [403] · `TryGetScrapeInteract404ErrorModel([NotNullWhen(true)] out ScrapeInteract404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopInteractiveScrapeBrowserSessionRequest` | `src/FirecrawlApi/Requests/Scraping/StopInteractiveScrapeBrowserSessionRequest.cs` |
| `SuccessResponse` | `src/FirecrawlApi/Models/SuccessResponse.cs` |
| `StopInteractiveScrapeBrowserSessionError` | `src/FirecrawlApi/Errors/StopInteractiveScrapeBrowserSessionError.cs` |
| `ScrapeInteract403ErrorModel` | `src/FirecrawlApi/Models/ScrapeInteract403ErrorModel.cs` |
| `ScrapeInteract404ErrorModel` | `src/FirecrawlApi/Models/ScrapeInteract404ErrorModel.cs` |

