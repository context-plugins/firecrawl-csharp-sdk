<!-- Generated file — do not edit; regenerated with the SDK. -->

# Extraction — operations

Accessor: `client.Extraction` · Source: `src/FirecrawlApi/Api/Extraction.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExtractData

- **Auth**: `options.BearerAuth`
- **Signature**: `ExtractData(ExtractDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ExtractResponse`
- **Error**: `ApiException<ExtractDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetExtract400Error1(out Extract400Error1)` [400] · `TryGetExtract500Error1(out Extract500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ExtractDataRequest` | `src/FirecrawlApi/Requests/Extraction/ExtractDataRequest.cs` |
| `ExtractRequest` | `src/FirecrawlApi/Models/ExtractRequest.cs` |
| `ExtractResponse` | `src/FirecrawlApi/Models/ExtractResponse.cs` |
| `ExtractDataError` | `src/FirecrawlApi/Errors/ExtractDataError.cs` |
| `Extract400Error1` | `src/FirecrawlApi/Models/Extract400Error1.cs` |
| `Extract500Error1` | `src/FirecrawlApi/Models/Extract500Error1.cs` |

### GetExtractStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetExtractStatus(GetExtractStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ExtractStatusResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetExtractStatusRequest` | `src/FirecrawlApi/Requests/Extraction/GetExtractStatusRequest.cs` |
| `ExtractStatusResponse` | `src/FirecrawlApi/Models/ExtractStatusResponse.cs` |

