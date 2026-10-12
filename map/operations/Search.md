<!-- Generated file — do not edit; regenerated with the SDK. -->

# Search — operations

Accessor: `client.Search` · Source: `src/FirecrawlApi/Api/Search.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchAndScrape

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchAndScrape(SearchAndScrapeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SearchResponse`
- **Error**: `ApiException<SearchAndScrapeError>` — **Case A (typed)**
- **Error accessors**: `TryGetSearch408Error1(out Search408Error1)` [408] · `TryGetSearch500Error1(out Search500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `SearchAndScrapeRequest` | `src/FirecrawlApi/Requests/Search/SearchAndScrapeRequest.cs` |
| `SearchRequest` | `src/FirecrawlApi/Models/SearchRequest.cs` |
| `SearchResponse` | `src/FirecrawlApi/Models/SearchResponse.cs` |
| `SearchAndScrapeError` | `src/FirecrawlApi/Errors/SearchAndScrapeError.cs` |
| `Search408Error1` | `src/FirecrawlApi/Models/Search408Error1.cs` |
| `Search500Error1` | `src/FirecrawlApi/Models/Search500Error1.cs` |

### SubmitSearchFeedback

- **Auth**: `options.BearerAuth`
- **Signature**: `SubmitSearchFeedback(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Returns**: `FeedbackResponse`
- **Error**: `ApiException<SubmitSearchFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetFeedbackErrorResponse(out FeedbackErrorResponse)` [400, 403, 404, 409, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitSearchFeedbackRequest` | `src/FirecrawlApi/Requests/Search/SubmitSearchFeedbackRequest.cs` |
| `SearchFeedbackRequest` | `src/FirecrawlApi/Models/SearchFeedbackRequest.cs` |
| `FeedbackResponse` | `src/FirecrawlApi/Models/FeedbackResponse.cs` |
| `SubmitSearchFeedbackError` | `src/FirecrawlApi/Errors/SubmitSearchFeedbackError.cs` |
| `FeedbackErrorResponse` | `src/FirecrawlApi/Models/FeedbackErrorResponse.cs` |

