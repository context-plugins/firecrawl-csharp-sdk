<!-- Generated file — do not edit; regenerated with the SDK. -->

# Billing — operations

Accessor: `client.Billing` · Source: `src/FirecrawlApi/Api/Billing.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCreditUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCreditUsage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TeamCreditUsageResponse`
- **Error**: `ApiException<GetCreditUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamCreditUsage404Error1(out TeamCreditUsage404Error1)` [404] · `TryGetTeamCreditUsage500Error1(out TeamCreditUsage500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `TeamCreditUsageResponse` | `src/FirecrawlApi/Models/TeamCreditUsageResponse.cs` |
| `GetCreditUsageError` | `src/FirecrawlApi/Errors/GetCreditUsageError.cs` |
| `TeamCreditUsage404Error1` | `src/FirecrawlApi/Models/TeamCreditUsage404Error1.cs` |
| `TeamCreditUsage500Error1` | `src/FirecrawlApi/Models/TeamCreditUsage500Error1.cs` |

### GetHistoricalCreditUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetHistoricalCreditUsage(GetHistoricalCreditUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `byApiKey` ← `ByApiKey`
- **Returns**: `TeamCreditUsageHistoricalResponse`
- **Error**: `ApiException<GetHistoricalCreditUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamCreditUsageHistorical500Error1(out TeamCreditUsageHistorical500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalCreditUsageRequest` | `src/FirecrawlApi/Requests/Billing/GetHistoricalCreditUsageRequest.cs` |
| `TeamCreditUsageHistoricalResponse` | `src/FirecrawlApi/Models/TeamCreditUsageHistoricalResponse.cs` |
| `GetHistoricalCreditUsageError` | `src/FirecrawlApi/Errors/GetHistoricalCreditUsageError.cs` |
| `TeamCreditUsageHistorical500Error1` | `src/FirecrawlApi/Models/TeamCreditUsageHistorical500Error1.cs` |

### GetHistoricalTokenUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetHistoricalTokenUsage(GetHistoricalTokenUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `byApiKey` ← `ByApiKey`
- **Returns**: `TeamTokenUsageHistoricalResponse`
- **Error**: `ApiException<GetHistoricalTokenUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamTokenUsageHistorical500Error1(out TeamTokenUsageHistorical500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoricalTokenUsageRequest` | `src/FirecrawlApi/Requests/Billing/GetHistoricalTokenUsageRequest.cs` |
| `TeamTokenUsageHistoricalResponse` | `src/FirecrawlApi/Models/TeamTokenUsageHistoricalResponse.cs` |
| `GetHistoricalTokenUsageError` | `src/FirecrawlApi/Errors/GetHistoricalTokenUsageError.cs` |
| `TeamTokenUsageHistorical500Error1` | `src/FirecrawlApi/Models/TeamTokenUsageHistorical500Error1.cs` |

### GetTokenUsage

- **Auth**: `options.BearerAuth`
- **Signature**: `GetTokenUsage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TeamTokenUsageResponse`
- **Error**: `ApiException<GetTokenUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetTeamTokenUsage404Error1(out TeamTokenUsage404Error1)` [404] · `TryGetTeamTokenUsage500Error1(out TeamTokenUsage500Error1)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `TeamTokenUsageResponse` | `src/FirecrawlApi/Models/TeamTokenUsageResponse.cs` |
| `GetTokenUsageError` | `src/FirecrawlApi/Errors/GetTokenUsageError.cs` |
| `TeamTokenUsage404Error1` | `src/FirecrawlApi/Models/TeamTokenUsage404Error1.cs` |
| `TeamTokenUsage500Error1` | `src/FirecrawlApi/Models/TeamTokenUsage500Error1.cs` |

