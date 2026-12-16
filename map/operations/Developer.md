<!-- Generated file — do not edit; regenerated with the SDK. -->

# Developer — operations

Accessor: `client.Developer` · Source: `src/FirecrawlApi/Api/Developer.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeveloperSearch

- **Auth**: `options.BearerAuth`
- **Signature**: `DeveloperSearch(DeveloperSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `k` ← `K`, `types` ← `Types`, `repos` ← `Repos`, `sources` ← `Sources`, `skills` ← `Skills`, `passages` ← `Passages`, `language` ← `Language`, `topic` ← `Topic`, `license` ← `License`, `min_stars` ← `MinStars`, `max_stars` ← `MaxStars`, `archived` ← `Archived`, `fork` ← `Fork`
- **Returns**: `DeveloperSearchResponse`
- **Result**: `Task<ApiResult<DeveloperSearchResponse, DeveloperSearchError>> DeveloperSearchAsResult(DeveloperSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeveloperSearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeveloperSearchRequest` | `src/FirecrawlApi/Requests/Developer/DeveloperSearchRequest.cs` |
| `TypesDoc` | `src/FirecrawlApi/Models/Enums/TypesDoc.cs` |
| `Skills` | `src/FirecrawlApi/Models/Enums/Skills.cs` |
| `DeveloperSearchResponse` | `src/FirecrawlApi/Models/DeveloperSearchResponse.cs` |
| `DeveloperSearchError` | `src/FirecrawlApi/Errors/DeveloperSearchError.cs` |

### DeveloperSearchPost

- **Auth**: `options.BearerAuth`
- **Signature**: `DeveloperSearchPost(DeveloperSearchPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DeveloperSearchResponse`
- **Result**: `Task<ApiResult<DeveloperSearchResponse, DeveloperSearchPostError>> DeveloperSearchPostAsResult(DeveloperSearchPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeveloperSearchPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeveloperSearchPostRequest` | `src/FirecrawlApi/Requests/Developer/DeveloperSearchPostRequest.cs` |
| `SearchDeveloperRequest` | `src/FirecrawlApi/Models/SearchDeveloperRequest.cs` |
| `DeveloperSearchResponse` | `src/FirecrawlApi/Models/DeveloperSearchResponse.cs` |
| `DeveloperSearchPostError` | `src/FirecrawlApi/Errors/DeveloperSearchPostError.cs` |

