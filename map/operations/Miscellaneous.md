<!-- Generated file — do not edit; regenerated with the SDK. -->

# Miscellaneous — operations

Accessor: `client.Miscellaneous` · Source: `src/FirecrawlApi/Api/Miscellaneous.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetQueueStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetQueueStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TeamQueueStatusResponse`
- **Result**: `Task<ApiResult<TeamQueueStatusResponse, RawError>> GetQueueStatusAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `TeamQueueStatusResponse` | `src/FirecrawlApi/Models/TeamQueueStatusResponse.cs` |

