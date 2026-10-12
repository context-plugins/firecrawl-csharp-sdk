<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mapping — operations

Accessor: `client.Mapping` · Source: `src/FirecrawlApi/Api/Mapping.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MapUrls

- **Auth**: `options.BearerAuth`
- **Signature**: `MapUrls(MapUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `MapResponse`
- **Error**: `ApiException<MapUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMap402Error1(out Map402Error1)` [402] · `TryGetMap429Error1(out Map429Error1)` [429] · `TryGetMap500Error1(out Map500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MapUrlsRequest` | `src/FirecrawlApi/Requests/Mapping/MapUrlsRequest.cs` |
| `MapRequest` | `src/FirecrawlApi/Models/MapRequest.cs` |
| `MapResponse` | `src/FirecrawlApi/Models/MapResponse.cs` |
| `MapUrlsError` | `src/FirecrawlApi/Errors/MapUrlsError.cs` |
| `Map402Error1` | `src/FirecrawlApi/Models/Map402Error1.cs` |
| `Map429Error1` | `src/FirecrawlApi/Models/Map429Error1.cs` |
| `Map500Error1` | `src/FirecrawlApi/Models/Map500Error1.cs` |

