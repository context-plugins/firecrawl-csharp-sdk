<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mapping — operations

Accessor: `client.Mapping` · Source: `src/FirecrawlApi/Api/Mapping.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MapUrls

- **Auth**: `options.BearerAuth`
- **Signature**: `MapUrls(MapUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `MapResponse`
- **Result**: `Task<ApiResult<MapResponse, MapUrlsError>> MapUrlsAsResult(MapUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MapUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMap402ErrorMapUrls([NotNullWhen(true)] out Map402ErrorMapUrls? value)` [402] · `TryGetMap429ErrorMapUrls([NotNullWhen(true)] out Map429ErrorMapUrls? value)` [429] · `TryGetMap500ErrorMapUrls([NotNullWhen(true)] out Map500ErrorMapUrls? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MapUrlsRequest` | `src/FirecrawlApi/Requests/Mapping/MapUrlsRequest.cs` |
| `MapRequest` | `src/FirecrawlApi/Models/MapRequest.cs` |
| `MapResponse` | `src/FirecrawlApi/Models/MapResponse.cs` |
| `MapUrlsError` | `src/FirecrawlApi/Errors/MapUrlsError.cs` |
| `Map402ErrorMapUrls` | `src/FirecrawlApi/Models/Map402ErrorMapUrls.cs` |
| `Map429ErrorMapUrls` | `src/FirecrawlApi/Models/Map429ErrorMapUrls.cs` |
| `Map500ErrorMapUrls` | `src/FirecrawlApi/Models/Map500ErrorMapUrls.cs` |

