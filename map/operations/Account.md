<!-- Generated file — do not edit; regenerated with the SDK. -->

# Account — operations

Accessor: `client.Account` · Source: `src/FirecrawlApi/Api/Account.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetActivity

- **Auth**: `options.BearerAuth`
- **Signature**: `GetActivity(GetActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `endpoint` ← `Endpoint`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `TeamActivityResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetActivityRequest` | `src/FirecrawlApi/Requests/Account/GetActivityRequest.cs` |
| `Endpoint1` | `src/FirecrawlApi/Models/Enums/Endpoint1.cs` |
| `TeamActivityResponse` | `src/FirecrawlApi/Models/TeamActivityResponse.cs` |

