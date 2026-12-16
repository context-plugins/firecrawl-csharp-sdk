<!-- Generated file — do not edit; regenerated with the SDK. -->

# ThreatProtection — operations

Accessor: `client.ThreatProtection` · Source: `src/FirecrawlApi/Api/ThreatProtection.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetThreatProtection

- **Auth**: `options.BearerAuth`
- **Signature**: `GetThreatProtection(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TeamThreatProtectionResponse`
- **Result**: `Task<ApiResult<TeamThreatProtectionResponse, GetThreatProtectionError>> GetThreatProtectionAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThreatProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamThreatProtectionResponse` | `src/FirecrawlApi/Models/TeamThreatProtectionResponse.cs` |
| `GetThreatProtectionError` | `src/FirecrawlApi/Errors/GetThreatProtectionError.cs` |

### UpdateThreatProtection

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateThreatProtection(UpdateThreatProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `TeamThreatProtectionResponse`
- **Result**: `Task<ApiResult<TeamThreatProtectionResponse, UpdateThreatProtectionError>> UpdateThreatProtectionAsResult(UpdateThreatProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThreatProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThreatProtectionRequest` | `src/FirecrawlApi/Requests/ThreatProtection/UpdateThreatProtectionRequest.cs` |
| `TeamThreatProtectionRequest` | `src/FirecrawlApi/Models/TeamThreatProtectionRequest.cs` |
| `TeamThreatProtectionResponse` | `src/FirecrawlApi/Models/TeamThreatProtectionResponse.cs` |
| `UpdateThreatProtectionError` | `src/FirecrawlApi/Errors/UpdateThreatProtectionError.cs` |

