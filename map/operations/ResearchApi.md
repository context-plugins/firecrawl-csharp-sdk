<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResearchApi — operations

Accessor: `client.ResearchApi` · Source: `src/FirecrawlApi/Api/ResearchApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ResearchGetPaper

- **Auth**: `options.BearerAuth`
- **Signature**: `ResearchGetPaper(ResearchGetPaperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `query` ← `Query`, `k` ← `K`
- **Returns**: `SearchResearchPapersResponse`
- **Result**: `Task<ApiResult<SearchResearchPapersResponse, ResearchGetPaperError>> ResearchGetPaperAsResult(ResearchGetPaperRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResearchGetPaperError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResearchGetPaperRequest` | `src/FirecrawlApi/Requests/ResearchApi/ResearchGetPaperRequest.cs` |
| `SearchResearchPapersResponse` | `src/FirecrawlApi/Models/AnyOf/SearchResearchPapersResponse.cs` |
| `ResearchGetPaperError` | `src/FirecrawlApi/Errors/ResearchGetPaperError.cs` |

### ResearchRelatedPapers

- **Auth**: `options.BearerAuth`
- **Signature**: `ResearchRelatedPapers(ResearchRelatedPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Intent`
- **Query params (wire ← C#)**: `intent` ← `Intent`, `mode` ← `Mode`, `k` ← `K`, `rerank` ← `Rerank`, `anchor` ← `Anchor`
- **Returns**: `ResearchSimilarPapersResponse`
- **Result**: `Task<ApiResult<ResearchSimilarPapersResponse, ResearchRelatedPapersError>> ResearchRelatedPapersAsResult(ResearchRelatedPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResearchRelatedPapersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResearchRelatedPapersRequest` | `src/FirecrawlApi/Requests/ResearchApi/ResearchRelatedPapersRequest.cs` |
| `ModeResearchRelatedPapers` | `src/FirecrawlApi/Models/Enums/ModeResearchRelatedPapers.cs` |
| `ResearchSimilarPapersResponse` | `src/FirecrawlApi/Models/ResearchSimilarPapersResponse.cs` |
| `ResearchRelatedPapersError` | `src/FirecrawlApi/Errors/ResearchRelatedPapersError.cs` |

### ResearchSearchPapers

- **Auth**: `options.BearerAuth`
- **Signature**: `ResearchSearchPapers(ResearchSearchPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `k` ← `K`, `authors` ← `Authors`, `categories` ← `Categories`, `from` ← `From`, `to` ← `To`
- **Returns**: `ResearchSearchPapersResponse`
- **Result**: `Task<ApiResult<ResearchSearchPapersResponse, ResearchSearchPapersError>> ResearchSearchPapersAsResult(ResearchSearchPapersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResearchSearchPapersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResearchSearchPapersRequest` | `src/FirecrawlApi/Requests/ResearchApi/ResearchSearchPapersRequest.cs` |
| `ResearchSearchPapersResponse` | `src/FirecrawlApi/Models/ResearchSearchPapersResponse.cs` |
| `ResearchSearchPapersError` | `src/FirecrawlApi/Errors/ResearchSearchPapersError.cs` |

