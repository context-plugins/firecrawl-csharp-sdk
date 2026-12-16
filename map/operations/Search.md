<!-- Generated file — do not edit; regenerated with the SDK. -->

# Search — operations

Accessor: `client.Search` · Source: `src/FirecrawlApi/Api/Search.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchAndScrape

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchAndScrape(SearchAndScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SearchResponse`
- **Result**: `Task<ApiResult<SearchResponse, SearchAndScrapeError>> SearchAndScrapeAsResult(SearchAndScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchAndScrapeError>` — **Case A (typed)**
- **Error accessors**: `TryGetSearch408ErrorSearchAndScrape([NotNullWhen(true)] out Search408ErrorSearchAndScrape? value)` [408] · `TryGetSearch500ErrorSearchAndScrape([NotNullWhen(true)] out Search500ErrorSearchAndScrape? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchAndScrapeRequest` | `src/FirecrawlApi/Requests/Search/SearchAndScrapeRequest.cs` |
| `SearchRequest` | `src/FirecrawlApi/Models/SearchRequest.cs` |
| `SearchResponse` | `src/FirecrawlApi/Models/SearchResponse.cs` |
| `SearchAndScrapeError` | `src/FirecrawlApi/Errors/SearchAndScrapeError.cs` |
| `Search408ErrorSearchAndScrape` | `src/FirecrawlApi/Models/Search408ErrorSearchAndScrape.cs` |
| `Search500ErrorSearchAndScrape` | `src/FirecrawlApi/Models/Search500ErrorSearchAndScrape.cs` |

### SubmitSearchFeedback

- **Auth**: `options.BearerAuth`
- **Signature**: `SubmitSearchFeedback(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Returns**: `FeedbackResponse`
- **Result**: `Task<ApiResult<FeedbackResponse, SubmitSearchFeedbackError>> SubmitSearchFeedbackAsResult(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitSearchFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetFeedbackErrorResponse([NotNullWhen(true)] out FeedbackErrorResponse? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitSearchFeedbackRequest` | `src/FirecrawlApi/Requests/Search/SubmitSearchFeedbackRequest.cs` |
| `SearchFeedbackRequest` | `src/FirecrawlApi/Models/SearchFeedbackRequest.cs` |
| `FeedbackResponse` | `src/FirecrawlApi/Models/FeedbackResponse.cs` |
| `SubmitSearchFeedbackError` | `src/FirecrawlApi/Errors/SubmitSearchFeedbackError.cs` |
| `FeedbackErrorResponse` | `src/FirecrawlApi/Models/FeedbackErrorResponse.cs` |

