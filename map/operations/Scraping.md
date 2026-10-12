<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scraping — operations

Accessor: `client.Scraping` · Source: `src/FirecrawlApi/Api/Scraping.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelBatchScrape

- **Auth**: `options.BearerAuth`
- **Signature**: `CancelBatchScrape(CancelBatchScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BatchScrapeResponse`
- **Error**: `ApiException<CancelBatchScrapeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrape404Error1(out BatchScrape404Error1)` [404] · `TryGetBatchScrape500Error1(out BatchScrape500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CancelBatchScrapeRequest` | `src/FirecrawlApi/Requests/Scraping/CancelBatchScrapeRequest.cs` |
| `BatchScrapeResponse` | `src/FirecrawlApi/Models/BatchScrapeResponse.cs` |
| `CancelBatchScrapeError` | `src/FirecrawlApi/Errors/CancelBatchScrapeError.cs` |
| `BatchScrape404Error1` | `src/FirecrawlApi/Models/BatchScrape404Error1.cs` |
| `BatchScrape500Error1` | `src/FirecrawlApi/Models/BatchScrape500Error1.cs` |

### GetBatchScrapeErrors

- **Auth**: `options.BearerAuth`
- **Signature**: `GetBatchScrapeErrors(GetBatchScrapeErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CrawlErrorsResponseObj`
- **Error**: `ApiException<GetBatchScrapeErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrapeErrors402Error1(out BatchScrapeErrors402Error1)` [402] · `TryGetBatchScrapeErrors429Error1(out BatchScrapeErrors429Error1)` [429] · `TryGetBatchScrapeErrors500Error1(out BatchScrapeErrors500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchScrapeErrorsRequest` | `src/FirecrawlApi/Requests/Scraping/GetBatchScrapeErrorsRequest.cs` |
| `CrawlErrorsResponseObj` | `src/FirecrawlApi/Models/CrawlErrorsResponseObj.cs` |
| `GetBatchScrapeErrorsError` | `src/FirecrawlApi/Errors/GetBatchScrapeErrorsError.cs` |
| `BatchScrapeErrors402Error1` | `src/FirecrawlApi/Models/BatchScrapeErrors402Error1.cs` |
| `BatchScrapeErrors429Error1` | `src/FirecrawlApi/Models/BatchScrapeErrors429Error1.cs` |
| `BatchScrapeErrors500Error1` | `src/FirecrawlApi/Models/BatchScrapeErrors500Error1.cs` |

### GetBatchScrapeStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetBatchScrapeStatus(GetBatchScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BatchScrapeStatusResponseObj`
- **Error**: `ApiException<GetBatchScrapeStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrape402Error1(out BatchScrape402Error1)` [402] · `TryGetBatchScrape429Error1(out BatchScrape429Error1)` [429] · `TryGetBatchScrape500Error1(out BatchScrape500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchScrapeStatusRequest` | `src/FirecrawlApi/Requests/Scraping/GetBatchScrapeStatusRequest.cs` |
| `BatchScrapeStatusResponseObj` | `src/FirecrawlApi/Models/BatchScrapeStatusResponseObj.cs` |
| `GetBatchScrapeStatusError` | `src/FirecrawlApi/Errors/GetBatchScrapeStatusError.cs` |
| `BatchScrape402Error1` | `src/FirecrawlApi/Models/BatchScrape402Error1.cs` |
| `BatchScrape429Error1` | `src/FirecrawlApi/Models/BatchScrape429Error1.cs` |
| `BatchScrape500Error1` | `src/FirecrawlApi/Models/BatchScrape500Error1.cs` |

### GetScrapeStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetScrapeStatus(GetScrapeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `ScrapeResponse`
- **Error**: `ApiException<GetScrapeStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrape402Error21(out Scrape402Error21)` [402] · `TryGetScrape429Error21(out Scrape429Error21)` [429] · `TryGetScrape500Error21(out Scrape500Error21)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetScrapeStatusRequest` | `src/FirecrawlApi/Requests/Scraping/GetScrapeStatusRequest.cs` |
| `ScrapeResponse` | `src/FirecrawlApi/Models/ScrapeResponse.cs` |
| `GetScrapeStatusError` | `src/FirecrawlApi/Errors/GetScrapeStatusError.cs` |
| `Scrape402Error21` | `src/FirecrawlApi/Models/Scrape402Error21.cs` |
| `Scrape429Error21` | `src/FirecrawlApi/Models/Scrape429Error21.cs` |
| `Scrape500Error21` | `src/FirecrawlApi/Models/Scrape500Error21.cs` |

### InteractWithScrapeBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `InteractWithScrapeBrowserSession(InteractWithScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Returns**: `ScrapeInteractResponse`
- **Error**: `ApiException<InteractWithScrapeBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrapeInteract400Error1(out ScrapeInteract400Error1)` [400] · `TryGetScrapeInteract402Error1(out ScrapeInteract402Error1)` [402] · `TryGetScrapeInteract403Error1(out ScrapeInteract403Error1)` [403] · `TryGetScrapeInteract404Error1(out ScrapeInteract404Error1)` [404] · `TryGetScrapeInteract409Error1(out ScrapeInteract409Error1)` [409] · `TryGetScrapeInteract410Error1(out ScrapeInteract410Error1)` [410] · `TryGetScrapeInteract429Error1(out ScrapeInteract429Error1)` [429] · `TryGetScrapeInteract502Error1(out ScrapeInteract502Error1)` [502] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `InteractWithScrapeBrowserSessionRequest` | `src/FirecrawlApi/Requests/Scraping/InteractWithScrapeBrowserSessionRequest.cs` |
| `ScrapeInteractRequest` | `src/FirecrawlApi/Models/ScrapeInteractRequest.cs` |
| `ScrapeInteractResponse` | `src/FirecrawlApi/Models/ScrapeInteractResponse.cs` |
| `InteractWithScrapeBrowserSessionError` | `src/FirecrawlApi/Errors/InteractWithScrapeBrowserSessionError.cs` |
| `ScrapeInteract400Error1` | `src/FirecrawlApi/Models/ScrapeInteract400Error1.cs` |
| `ScrapeInteract402Error1` | `src/FirecrawlApi/Models/ScrapeInteract402Error1.cs` |
| `ScrapeInteract403Error1` | `src/FirecrawlApi/Models/ScrapeInteract403Error1.cs` |
| `ScrapeInteract404Error1` | `src/FirecrawlApi/Models/ScrapeInteract404Error1.cs` |
| `ScrapeInteract409Error1` | `src/FirecrawlApi/Models/ScrapeInteract409Error1.cs` |
| `ScrapeInteract410Error1` | `src/FirecrawlApi/Models/ScrapeInteract410Error1.cs` |
| `ScrapeInteract429Error1` | `src/FirecrawlApi/Models/ScrapeInteract429Error1.cs` |
| `ScrapeInteract502Error1` | `src/FirecrawlApi/Models/ScrapeInteract502Error1.cs` |

### ParseFile

- **Auth**: `options.BearerAuth`
- **Signature**: `ParseFile(ParseFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `File`
- **Returns**: `ScrapeResponse`
- **Error**: `ApiException<ParseFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetParse400Error1(out Parse400Error1)` [400] · `TryGetParse402Error1(out Parse402Error1)` [402] · `TryGetParse429Error1(out Parse429Error1)` [429] · `TryGetParse500Error1(out Parse500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ParseFileRequest` | `src/FirecrawlApi/Requests/Scraping/ParseFileRequest.cs` |
| `ParseOptions` | `src/FirecrawlApi/Models/ParseOptions.cs` |
| `ScrapeResponse` | `src/FirecrawlApi/Models/ScrapeResponse.cs` |
| `ParseFileError` | `src/FirecrawlApi/Errors/ParseFileError.cs` |
| `Parse400Error1` | `src/FirecrawlApi/Models/Parse400Error1.cs` |
| `Parse402Error1` | `src/FirecrawlApi/Models/Parse402Error1.cs` |
| `Parse429Error1` | `src/FirecrawlApi/Models/Parse429Error1.cs` |
| `Parse500Error1` | `src/FirecrawlApi/Models/Parse500Error1.cs` |

### ScrapeAndExtractFromUrl

- **Auth**: `options.BearerAuth`
- **Signature**: `ScrapeAndExtractFromUrl(ScrapeAndExtractFromUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ScrapeResponse`
- **Error**: `ApiException<ScrapeAndExtractFromUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrape402Error1(out Scrape402Error1)` [402] · `TryGetScrape429Error1(out Scrape429Error1)` [429] · `TryGetScrape500Error1(out Scrape500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ScrapeAndExtractFromUrlRequest` | `src/FirecrawlApi/Requests/Scraping/ScrapeAndExtractFromUrlRequest.cs` |
| `ScrapeRequest` | `src/FirecrawlApi/Models/ScrapeRequest.cs` |
| `ScrapeResponse` | `src/FirecrawlApi/Models/ScrapeResponse.cs` |
| `ScrapeAndExtractFromUrlError` | `src/FirecrawlApi/Errors/ScrapeAndExtractFromUrlError.cs` |
| `Scrape402Error1` | `src/FirecrawlApi/Models/Scrape402Error1.cs` |
| `Scrape429Error1` | `src/FirecrawlApi/Models/Scrape429Error1.cs` |
| `Scrape500Error1` | `src/FirecrawlApi/Models/Scrape500Error1.cs` |

### ScrapeAndExtractFromUrls

- **Auth**: `options.BearerAuth`
- **Signature**: `ScrapeAndExtractFromUrls(ScrapeAndExtractFromUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BatchScrapeResponseObj`
- **Error**: `ApiException<ScrapeAndExtractFromUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBatchScrape402Error1(out BatchScrape402Error1)` [402] · `TryGetBatchScrape429Error1(out BatchScrape429Error1)` [429] · `TryGetBatchScrape500Error1(out BatchScrape500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ScrapeAndExtractFromUrlsRequest` | `src/FirecrawlApi/Requests/Scraping/ScrapeAndExtractFromUrlsRequest.cs` |
| `BatchScrapeRequest` | `src/FirecrawlApi/Models/BatchScrapeRequest.cs` |
| `BatchScrapeResponseObj` | `src/FirecrawlApi/Models/BatchScrapeResponseObj.cs` |
| `ScrapeAndExtractFromUrlsError` | `src/FirecrawlApi/Errors/ScrapeAndExtractFromUrlsError.cs` |
| `BatchScrape402Error1` | `src/FirecrawlApi/Models/BatchScrape402Error1.cs` |
| `BatchScrape429Error1` | `src/FirecrawlApi/Models/BatchScrape429Error1.cs` |
| `BatchScrape500Error1` | `src/FirecrawlApi/Models/BatchScrape500Error1.cs` |

### StopInteractiveScrapeBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `StopInteractiveScrapeBrowserSession(StopInteractiveScrapeBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `SuccessResponse`
- **Error**: `ApiException<StopInteractiveScrapeBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetScrapeInteract403Error1(out ScrapeInteract403Error1)` [403] · `TryGetScrapeInteract404Error1(out ScrapeInteract404Error1)` [404] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `StopInteractiveScrapeBrowserSessionRequest` | `src/FirecrawlApi/Requests/Scraping/StopInteractiveScrapeBrowserSessionRequest.cs` |
| `SuccessResponse` | `src/FirecrawlApi/Models/SuccessResponse.cs` |
| `StopInteractiveScrapeBrowserSessionError` | `src/FirecrawlApi/Errors/StopInteractiveScrapeBrowserSessionError.cs` |
| `ScrapeInteract403Error1` | `src/FirecrawlApi/Models/ScrapeInteract403Error1.cs` |
| `ScrapeInteract404Error1` | `src/FirecrawlApi/Models/ScrapeInteract404Error1.cs` |

