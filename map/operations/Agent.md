<!-- Generated file — do not edit; regenerated with the SDK. -->

# Agent — operations

Accessor: `client.Agent` · Source: `src/FirecrawlApi/Api/Agent.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelAgent

- **Auth**: `options.BearerAuth`
- **Signature**: `CancelAgent(CancelAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `SuccessResponse`
- **Result**: `Task<ApiResult<SuccessResponse, RawError>> CancelAgentAsResult(CancelAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelAgentRequest` | `src/FirecrawlApi/Requests/Agent/CancelAgentRequest.cs` |
| `SuccessResponse` | `src/FirecrawlApi/Models/SuccessResponse.cs` |

### GetAgentStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetAgentStatus(GetAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `AgentResponseGetAgentStatus`
- **Result**: `Task<ApiResult<AgentResponseGetAgentStatus, RawError>> GetAgentStatusAsResult(GetAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAgentStatusRequest` | `src/FirecrawlApi/Requests/Agent/GetAgentStatusRequest.cs` |
| `AgentResponseGetAgentStatus` | `src/FirecrawlApi/Models/AgentResponseGetAgentStatus.cs` |

### StartAgent

- **Auth**: `options.BearerAuth`
- **Signature**: `StartAgent(StartAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AgentResponse`
- **Result**: `Task<ApiResult<AgentResponse, StartAgentError>> StartAgentAsResult(StartAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetAgent402ErrorStartAgent([NotNullWhen(true)] out Agent402ErrorStartAgent? value)` [402] · `TryGetAgent429ErrorStartAgent([NotNullWhen(true)] out Agent429ErrorStartAgent? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAgentRequest` | `src/FirecrawlApi/Requests/Agent/StartAgentRequest.cs` |
| `AgentRequest` | `src/FirecrawlApi/Models/AgentRequest.cs` |
| `AgentResponse` | `src/FirecrawlApi/Models/AgentResponse.cs` |
| `StartAgentError` | `src/FirecrawlApi/Errors/StartAgentError.cs` |
| `Agent402ErrorStartAgent` | `src/FirecrawlApi/Models/Agent402ErrorStartAgent.cs` |
| `Agent429ErrorStartAgent` | `src/FirecrawlApi/Models/Agent429ErrorStartAgent.cs` |

