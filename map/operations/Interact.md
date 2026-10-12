<!-- Generated file — do not edit; regenerated with the SDK. -->

# Interact — operations

Accessor: `client.Interact` · Source: `src/FirecrawlApi/Api/Interact.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateBrowserSession(CreateBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `InteractResponse`
- **Error**: `ApiException<CreateBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteract402Error1(out Interact402Error1)` [402] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBrowserSessionRequest` | `src/FirecrawlApi/Requests/Interact/CreateBrowserSessionRequest.cs` |
| `InteractRequest` | `src/FirecrawlApi/Models/InteractRequest.cs` |
| `InteractResponse` | `src/FirecrawlApi/Models/InteractResponse.cs` |
| `CreateBrowserSessionError` | `src/FirecrawlApi/Errors/CreateBrowserSessionError.cs` |
| `Interact402Error1` | `src/FirecrawlApi/Models/Interact402Error1.cs` |

### DeleteBrowserSession

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteBrowserSession(DeleteBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `InteractResponse2`
- **Error**: `ApiException<DeleteBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteract402Error1(out Interact402Error1)` [402] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBrowserSessionRequest` | `src/FirecrawlApi/Requests/Interact/DeleteBrowserSessionRequest.cs` |
| `InteractResponse2` | `src/FirecrawlApi/Models/InteractResponse2.cs` |
| `DeleteBrowserSessionError` | `src/FirecrawlApi/Errors/DeleteBrowserSessionError.cs` |
| `Interact402Error1` | `src/FirecrawlApi/Models/Interact402Error1.cs` |

### ExecuteBrowserCode

- **Auth**: `options.BearerAuth`
- **Signature**: `ExecuteBrowserCode(ExecuteBrowserCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`, `Body`
- **Returns**: `InteractExecuteResponse`
- **Error**: `ApiException<ExecuteBrowserCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteractExecute402Error1(out InteractExecute402Error1)` [402] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteBrowserCodeRequest` | `src/FirecrawlApi/Requests/Interact/ExecuteBrowserCodeRequest.cs` |
| `InteractExecuteRequest` | `src/FirecrawlApi/Models/InteractExecuteRequest.cs` |
| `InteractExecuteResponse` | `src/FirecrawlApi/Models/InteractExecuteResponse.cs` |
| `ExecuteBrowserCodeError` | `src/FirecrawlApi/Errors/ExecuteBrowserCodeError.cs` |
| `InteractExecute402Error1` | `src/FirecrawlApi/Models/InteractExecute402Error1.cs` |

### ListBrowserSessions

- **Auth**: `options.BearerAuth`
- **Signature**: `ListBrowserSessions(ListBrowserSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`
- **Returns**: `InteractResponse1`
- **Error**: `ApiException<ListBrowserSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInteract402Error1(out Interact402Error1)` [402] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrowserSessionsRequest` | `src/FirecrawlApi/Requests/Interact/ListBrowserSessionsRequest.cs` |
| `Status10` | `src/FirecrawlApi/Models/Enums/Status10.cs` |
| `InteractResponse1` | `src/FirecrawlApi/Models/InteractResponse1.cs` |
| `ListBrowserSessionsError` | `src/FirecrawlApi/Errors/ListBrowserSessionsError.cs` |
| `Interact402Error1` | `src/FirecrawlApi/Models/Interact402Error1.cs` |

