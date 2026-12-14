<!-- Generated file — do not edit; regenerated with the SDK. -->

# Monitoring — operations

Accessor: `client.Monitoring` · Source: `src/FirecrawlApi/Api/Monitoring.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMonitor

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateMonitor(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `MonitorResponse`
- **Error**: `ApiException<CreateMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMonitorRequest` | `src/FirecrawlApi/Requests/Monitoring/CreateMonitorRequest.cs` |
| `MonitorCreateRequest` | `src/FirecrawlApi/Models/MonitorCreateRequest.cs` |
| `MonitorResponse` | `src/FirecrawlApi/Models/MonitorResponse.cs` |
| `CreateMonitorError` | `src/FirecrawlApi/Errors/CreateMonitorError.cs` |

### DeleteMonitor

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteMonitor(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`
- **Returns**: `SuccessResponse`
- **Error**: `ApiException<DeleteMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMonitorRequest` | `src/FirecrawlApi/Requests/Monitoring/DeleteMonitorRequest.cs` |
| `SuccessResponse` | `src/FirecrawlApi/Models/SuccessResponse.cs` |
| `DeleteMonitorError` | `src/FirecrawlApi/Errors/DeleteMonitorError.cs` |

### GetMonitor

- **Auth**: `options.BearerAuth`
- **Signature**: `GetMonitor(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`
- **Returns**: `MonitorResponse`
- **Error**: `ApiException<GetMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMonitorRequest` | `src/FirecrawlApi/Requests/Monitoring/GetMonitorRequest.cs` |
| `MonitorResponse` | `src/FirecrawlApi/Models/MonitorResponse.cs` |
| `GetMonitorError` | `src/FirecrawlApi/Errors/GetMonitorError.cs` |

### GetMonitorCheck

- **Auth**: `options.BearerAuth`
- **Signature**: `GetMonitorCheck(GetMonitorCheckRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`, `CheckId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `skip` ← `Skip`, `status` ← `Status`
- **Returns**: `MonitorCheckDetailResponse`
- **Error**: `ApiException<GetMonitorCheckError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMonitorCheckRequest` | `src/FirecrawlApi/Requests/Monitoring/GetMonitorCheckRequest.cs` |
| `StatusSame` | `src/FirecrawlApi/Models/Enums/StatusSame.cs` |
| `MonitorCheckDetailResponse` | `src/FirecrawlApi/Models/MonitorCheckDetailResponse.cs` |
| `GetMonitorCheckError` | `src/FirecrawlApi/Errors/GetMonitorCheckError.cs` |

### ListMonitorChecks

- **Auth**: `options.BearerAuth`
- **Signature**: `ListMonitorChecks(ListMonitorChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `status` ← `Status`
- **Returns**: `MonitorCheckListResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMonitorChecksRequest` | `src/FirecrawlApi/Requests/Monitoring/ListMonitorChecksRequest.cs` |
| `StatusQueued` | `src/FirecrawlApi/Models/Enums/StatusQueued.cs` |
| `MonitorCheckListResponse` | `src/FirecrawlApi/Models/MonitorCheckListResponse.cs` |

### ListMonitors

- **Auth**: `options.BearerAuth`
- **Signature**: `ListMonitors(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `MonitorListResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMonitorsRequest` | `src/FirecrawlApi/Requests/Monitoring/ListMonitorsRequest.cs` |
| `MonitorListResponse` | `src/FirecrawlApi/Models/MonitorListResponse.cs` |

### RunMonitor

- **Auth**: `options.BearerAuth`
- **Signature**: `RunMonitor(RunMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`
- **Returns**: `MonitorRunResponse`
- **Error**: `ApiException<RunMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RunMonitorRequest` | `src/FirecrawlApi/Requests/Monitoring/RunMonitorRequest.cs` |
| `MonitorRunResponse` | `src/FirecrawlApi/Models/MonitorRunResponse.cs` |
| `RunMonitorError` | `src/FirecrawlApi/Errors/RunMonitorError.cs` |

### UpdateMonitor

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateMonitor(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`, `Body`
- **Returns**: `MonitorResponse`
- **Error**: `ApiException<UpdateMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMonitorRequest` | `src/FirecrawlApi/Requests/Monitoring/UpdateMonitorRequest.cs` |
| `MonitorUpdateRequest` | `src/FirecrawlApi/Models/MonitorUpdateRequest.cs` |
| `MonitorResponse` | `src/FirecrawlApi/Models/MonitorResponse.cs` |
| `UpdateMonitorError` | `src/FirecrawlApi/Errors/UpdateMonitorError.cs` |

