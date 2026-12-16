<!-- Generated file — do not edit; regenerated with the SDK. -->

# Billing — operations

Accessor: `client.Billing` · Source: `src/FirecrawlApi/Api/Billing.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCreditUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCreditUsage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TeamCreditUsageResponse`
- **Result**: `Task<ApiResult<TeamCreditUsageResponse, GetCreditUsageError>> GetCreditUsageAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCreditUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamCreditUsage404ErrorGetCreditUsage([NotNullWhen(true)] out TeamCreditUsage404ErrorGetCreditUsage? value)` [404] · `TryGetTeamCreditUsage500ErrorGetCreditUsage([NotNullWhen(true)] out TeamCreditUsage500ErrorGetCreditUsage? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamCreditUsageResponse` | `src/FirecrawlApi/Models/TeamCreditUsageResponse.cs` |
| `GetCreditUsageError` | `src/FirecrawlApi/Errors/GetCreditUsageError.cs` |
| `TeamCreditUsage404ErrorGetCreditUsage` | `src/FirecrawlApi/Models/TeamCreditUsage404ErrorGetCreditUsage.cs` |
| `TeamCreditUsage500ErrorGetCreditUsage` | `src/FirecrawlApi/Models/TeamCreditUsage500ErrorGetCreditUsage.cs` |

### GetHistoricalCreditUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetHistoricalCreditUsage(GetHistoricalCreditUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `byApiKey` ← `ByApiKey`
- **Returns**: `TeamCreditUsageHistoricalResponse`
- **Result**: `Task<ApiResult<TeamCreditUsageHistoricalResponse, GetHistoricalCreditUsageError>> GetHistoricalCreditUsageAsResult(GetHistoricalCreditUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetHistoricalCreditUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage([NotNullWhen(true)] out TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalCreditUsageRequest` | `src/FirecrawlApi/Requests/Billing/GetHistoricalCreditUsageRequest.cs` |
| `TeamCreditUsageHistoricalResponse` | `src/FirecrawlApi/Models/TeamCreditUsageHistoricalResponse.cs` |
| `GetHistoricalCreditUsageError` | `src/FirecrawlApi/Errors/GetHistoricalCreditUsageError.cs` |
| `TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage` | `src/FirecrawlApi/Models/TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage.cs` |

### GetHistoricalTokenUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetHistoricalTokenUsage(GetHistoricalTokenUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `byApiKey` ← `ByApiKey`
- **Returns**: `TeamTokenUsageHistoricalResponse`
- **Result**: `Task<ApiResult<TeamTokenUsageHistoricalResponse, GetHistoricalTokenUsageError>> GetHistoricalTokenUsageAsResult(GetHistoricalTokenUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetHistoricalTokenUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage([NotNullWhen(true)] out TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalTokenUsageRequest` | `src/FirecrawlApi/Requests/Billing/GetHistoricalTokenUsageRequest.cs` |
| `TeamTokenUsageHistoricalResponse` | `src/FirecrawlApi/Models/TeamTokenUsageHistoricalResponse.cs` |
| `GetHistoricalTokenUsageError` | `src/FirecrawlApi/Errors/GetHistoricalTokenUsageError.cs` |
| `TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage` | `src/FirecrawlApi/Models/TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage.cs` |

### GetTokenUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetTokenUsage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TeamTokenUsageResponse`
- **Result**: `Task<ApiResult<TeamTokenUsageResponse, GetTokenUsageError>> GetTokenUsageAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTokenUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamTokenUsage404ErrorGetTokenUsage([NotNullWhen(true)] out TeamTokenUsage404ErrorGetTokenUsage? value)` [404] · `TryGetTeamTokenUsage500ErrorGetTokenUsage([NotNullWhen(true)] out TeamTokenUsage500ErrorGetTokenUsage? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamTokenUsageResponse` | `src/FirecrawlApi/Models/TeamTokenUsageResponse.cs` |
| `GetTokenUsageError` | `src/FirecrawlApi/Errors/GetTokenUsageError.cs` |
| `TeamTokenUsage404ErrorGetTokenUsage` | `src/FirecrawlApi/Models/TeamTokenUsage404ErrorGetTokenUsage.cs` |
| `TeamTokenUsage500ErrorGetTokenUsage` | `src/FirecrawlApi/Models/TeamTokenUsage500ErrorGetTokenUsage.cs` |

