<!-- Generated file — do not edit; regenerated with the SDK. -->

# Agent — operations

Accessor: `client.Agent` · Source: `src/FirecrawlApi/Api/Agent.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelAgent

- **Auth**: `options.BearerAuth`
- **Signature**: `CancelAgent(CancelAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `SuccessResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelAgentRequest` | `src/FirecrawlApi/Requests/Agent/CancelAgentRequest.cs` |
| `SuccessResponse` | `src/FirecrawlApi/Models/SuccessResponse.cs` |

### GetAgentStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetAgentStatus(GetAgentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `AgentResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAgentStatusRequest` | `src/FirecrawlApi/Requests/Agent/GetAgentStatusRequest.cs` |
| `AgentResponse1` | `src/FirecrawlApi/Models/AgentResponse1.cs` |

### StartAgent

- **Auth**: `options.BearerAuth`
- **Signature**: `StartAgent(StartAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AgentResponse`
- **Error**: `ApiException<StartAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetAgent402Error1(out Agent402Error1)` [402] · `TryGetAgent429Error1(out Agent429Error1)` [429] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `StartAgentRequest` | `src/FirecrawlApi/Requests/Agent/StartAgentRequest.cs` |
| `AgentRequest` | `src/FirecrawlApi/Models/AgentRequest.cs` |
| `AgentResponse` | `src/FirecrawlApi/Models/AgentResponse.cs` |
| `StartAgentError` | `src/FirecrawlApi/Errors/StartAgentError.cs` |
| `Agent402Error1` | `src/FirecrawlApi/Models/Agent402Error1.cs` |
| `Agent429Error1` | `src/FirecrawlApi/Models/Agent429Error1.cs` |

