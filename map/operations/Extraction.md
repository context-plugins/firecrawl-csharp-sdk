<!-- Generated file — do not edit; regenerated with the SDK. -->

# Extraction — operations

Accessor: `client.Extraction` · Source: `src/FirecrawlApi/Api/Extraction.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExtractData

- **Auth**: `options.BearerAuth`
- **Signature**: `ExtractData(ExtractDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ExtractResponse`
- **Result**: `Task<ApiResult<ExtractResponse, ExtractDataError>> ExtractDataAsResult(ExtractDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExtractDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetExtract400ErrorExtractData([NotNullWhen(true)] out Extract400ErrorExtractData? value)` [400] · `TryGetExtract500ErrorExtractData([NotNullWhen(true)] out Extract500ErrorExtractData? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtractDataRequest` | `src/FirecrawlApi/Requests/Extraction/ExtractDataRequest.cs` |
| `ExtractRequest` | `src/FirecrawlApi/Models/ExtractRequest.cs` |
| `ExtractResponse` | `src/FirecrawlApi/Models/ExtractResponse.cs` |
| `ExtractDataError` | `src/FirecrawlApi/Errors/ExtractDataError.cs` |
| `Extract400ErrorExtractData` | `src/FirecrawlApi/Models/Extract400ErrorExtractData.cs` |
| `Extract500ErrorExtractData` | `src/FirecrawlApi/Models/Extract500ErrorExtractData.cs` |

### GetExtractStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetExtractStatus(GetExtractStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ExtractStatusResponse`
- **Result**: `Task<ApiResult<ExtractStatusResponse, RawError>> GetExtractStatusAsResult(GetExtractStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetExtractStatusRequest` | `src/FirecrawlApi/Requests/Extraction/GetExtractStatusRequest.cs` |
| `ExtractStatusResponse` | `src/FirecrawlApi/Models/ExtractStatusResponse.cs` |

