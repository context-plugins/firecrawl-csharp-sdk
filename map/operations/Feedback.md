<!-- Generated file — do not edit; regenerated with the SDK. -->

# Feedback — operations

Accessor: `client.Feedback` · Source: `src/FirecrawlApi/Api/Feedback.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SubmitEndpointFeedback

- **Auth**: `options.BearerAuth`
- **Signature**: `SubmitEndpointFeedback(SubmitEndpointFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FeedbackResponse`
- **Result**: `Task<ApiResult<FeedbackResponse, SubmitEndpointFeedbackError>> SubmitEndpointFeedbackAsResult(SubmitEndpointFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitEndpointFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetFeedbackErrorResponse([NotNullWhen(true)] out FeedbackErrorResponse? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitEndpointFeedbackRequest` | `src/FirecrawlApi/Requests/Feedback/SubmitEndpointFeedbackRequest.cs` |
| `EndpointFeedbackRequest` | `src/FirecrawlApi/Models/EndpointFeedbackRequest.cs` |
| `FeedbackResponse` | `src/FirecrawlApi/Models/FeedbackResponse.cs` |
| `SubmitEndpointFeedbackError` | `src/FirecrawlApi/Errors/SubmitEndpointFeedbackError.cs` |
| `FeedbackErrorResponse` | `src/FirecrawlApi/Models/FeedbackErrorResponse.cs` |

### SubmitSearchFeedback

- **Auth**: `options.BearerAuth`
- **Signature**: `SubmitSearchFeedback(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Returns**: `FeedbackResponse`
- **Result**: `Task<ApiResult<FeedbackResponse, SubmitSearchFeedbackError>> SubmitSearchFeedbackAsResult(SubmitSearchFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitSearchFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetFeedbackErrorResponse([NotNullWhen(true)] out FeedbackErrorResponse? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitSearchFeedbackRequest` | `src/FirecrawlApi/Requests/Search/SubmitSearchFeedbackRequest.cs` |
| `SearchFeedbackRequest` | `src/FirecrawlApi/Models/SearchFeedbackRequest.cs` |
| `FeedbackResponse` | `src/FirecrawlApi/Models/FeedbackResponse.cs` |
| `SubmitSearchFeedbackError` | `src/FirecrawlApi/Errors/SubmitSearchFeedbackError.cs` |
| `FeedbackErrorResponse` | `src/FirecrawlApi/Models/FeedbackErrorResponse.cs` |

