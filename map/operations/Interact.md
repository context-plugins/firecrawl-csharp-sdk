<!-- Generated file — do not edit; regenerated with the SDK. -->

# Interact — operations

Accessor: `client.Interact` · Source: `src/FirecrawlApi/Api/Interact.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateBrowserSession(CreateBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `InteractResponse`
- **Result**: `Task<ApiResult<InteractResponse, CreateBrowserSessionError>> CreateBrowserSessionAsResult(CreateBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteract402ErrorModel([NotNullWhen(true)] out Interact402ErrorModel? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBrowserSessionRequest` | `src/FirecrawlApi/Requests/Interact/CreateBrowserSessionRequest.cs` |
| `InteractRequest` | `src/FirecrawlApi/Models/InteractRequest.cs` |
| `InteractResponse` | `src/FirecrawlApi/Models/InteractResponse.cs` |
| `CreateBrowserSessionError` | `src/FirecrawlApi/Errors/CreateBrowserSessionError.cs` |
| `Interact402ErrorModel` | `src/FirecrawlApi/Models/Interact402ErrorModel.cs` |

### DeleteBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteBrowserSession(DeleteBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `InteractResponseDeleteBrowserSession`
- **Result**: `Task<ApiResult<InteractResponseDeleteBrowserSession, DeleteBrowserSessionError>> DeleteBrowserSessionAsResult(DeleteBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteract402ErrorModel([NotNullWhen(true)] out Interact402ErrorModel? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBrowserSessionRequest` | `src/FirecrawlApi/Requests/Interact/DeleteBrowserSessionRequest.cs` |
| `InteractResponseDeleteBrowserSession` | `src/FirecrawlApi/Models/InteractResponseDeleteBrowserSession.cs` |
| `DeleteBrowserSessionError` | `src/FirecrawlApi/Errors/DeleteBrowserSessionError.cs` |
| `Interact402ErrorModel` | `src/FirecrawlApi/Models/Interact402ErrorModel.cs` |

### ExecuteBrowserCode

- **Auth**: `options.BearerAuth`
- **Signature**: `ExecuteBrowserCode(ExecuteBrowserCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`, `Body`
- **Returns**: `InteractExecuteResponse`
- **Result**: `Task<ApiResult<InteractExecuteResponse, ExecuteBrowserCodeError>> ExecuteBrowserCodeAsResult(ExecuteBrowserCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteBrowserCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteractExecute402ErrorExecuteBrowserCode([NotNullWhen(true)] out InteractExecute402ErrorExecuteBrowserCode? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteBrowserCodeRequest` | `src/FirecrawlApi/Requests/Interact/ExecuteBrowserCodeRequest.cs` |
| `InteractExecuteRequest` | `src/FirecrawlApi/Models/InteractExecuteRequest.cs` |
| `InteractExecuteResponse` | `src/FirecrawlApi/Models/InteractExecuteResponse.cs` |
| `ExecuteBrowserCodeError` | `src/FirecrawlApi/Errors/ExecuteBrowserCodeError.cs` |
| `InteractExecute402ErrorExecuteBrowserCode` | `src/FirecrawlApi/Models/InteractExecute402ErrorExecuteBrowserCode.cs` |

### ListBrowserSessions

- **Auth**: `options.BearerAuth`
- **Signature**: `ListBrowserSessions(ListBrowserSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`
- **Returns**: `InteractResponseListBrowserSessions`
- **Result**: `Task<ApiResult<InteractResponseListBrowserSessions, ListBrowserSessionsError>> ListBrowserSessionsAsResult(ListBrowserSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBrowserSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteract402ErrorModel([NotNullWhen(true)] out Interact402ErrorModel? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrowserSessionsRequest` | `src/FirecrawlApi/Requests/Interact/ListBrowserSessionsRequest.cs` |
| `StatusDestroyed` | `src/FirecrawlApi/Models/Enums/StatusDestroyed.cs` |
| `InteractResponseListBrowserSessions` | `src/FirecrawlApi/Models/InteractResponseListBrowserSessions.cs` |
| `ListBrowserSessionsError` | `src/FirecrawlApi/Errors/ListBrowserSessionsError.cs` |
| `Interact402ErrorModel` | `src/FirecrawlApi/Models/Interact402ErrorModel.cs` |

