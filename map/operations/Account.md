<!-- Generated file — do not edit; regenerated with the SDK. -->

# Account — operations

Accessor: `client.Account` · Source: `src/FirecrawlApi/Api/Account.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetActivity

- **Auth**: `options.BearerAuth`
- **Signature**: `GetActivity(GetActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `endpoint` ← `Endpoint`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `TeamActivityResponse`
- **Result**: `Task<ApiResult<TeamActivityResponse, RawError>> GetActivityAsResult(GetActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetActivityRequest` | `src/FirecrawlApi/Requests/Account/GetActivityRequest.cs` |
| `EndpointGetActivity` | `src/FirecrawlApi/Models/Enums/EndpointGetActivity.cs` |
| `TeamActivityResponse` | `src/FirecrawlApi/Models/TeamActivityResponse.cs` |

