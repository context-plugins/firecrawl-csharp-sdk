<!-- Generated file — do not edit; regenerated with the SDK. -->

# Support — operations

Accessor: `client.Support` · Source: `src/FirecrawlApi/Api/Support.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AskSupportAgent

- **Auth**: `options.BearerAuth`
- **Signature**: `AskSupportAgent(AskSupportAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SupportAskResponse`
- **Result**: `Task<ApiResult<SupportAskResponse, AskSupportAgentError>> AskSupportAgentAsResult(AskSupportAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AskSupportAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetSupportProxyErrorResponse([NotNullWhen(true)] out SupportProxyErrorResponse? value)` [400, 401, 503, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AskSupportAgentRequest` | `src/FirecrawlApi/Requests/Support/AskSupportAgentRequest.cs` |
| `SupportAskRequest` | `src/FirecrawlApi/Models/SupportAskRequest.cs` |
| `SupportAskResponse` | `src/FirecrawlApi/Models/SupportAskResponse.cs` |
| `AskSupportAgentError` | `src/FirecrawlApi/Errors/AskSupportAgentError.cs` |
| `SupportProxyErrorResponse` | `src/FirecrawlApi/Models/SupportProxyErrorResponse.cs` |

### SearchSupportDocs

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchSupportDocs(SearchSupportDocsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SupportDocsSearchResponse`
- **Result**: `Task<ApiResult<SupportDocsSearchResponse, SearchSupportDocsError>> SearchSupportDocsAsResult(SearchSupportDocsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchSupportDocsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSupportProxyErrorResponse([NotNullWhen(true)] out SupportProxyErrorResponse? value)` [400, 401, 503, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchSupportDocsRequest` | `src/FirecrawlApi/Requests/Support/SearchSupportDocsRequest.cs` |
| `SupportDocsSearchRequest` | `src/FirecrawlApi/Models/SupportDocsSearchRequest.cs` |
| `SupportDocsSearchResponse` | `src/FirecrawlApi/Models/SupportDocsSearchResponse.cs` |
| `SearchSupportDocsError` | `src/FirecrawlApi/Errors/SearchSupportDocsError.cs` |
| `SupportProxyErrorResponse` | `src/FirecrawlApi/Models/SupportProxyErrorResponse.cs` |

