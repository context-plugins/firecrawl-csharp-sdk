using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class SubmitEndpointFeedbackError : ApiError
{
    private readonly Optional<FeedbackErrorResponse> _feedbackErrorResponseValue;

    private SubmitEndpointFeedbackError(Optional<FeedbackErrorResponse> feedbackErrorResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _feedbackErrorResponseValue = feedbackErrorResponseValue;
    }

    private static SubmitEndpointFeedbackError AsFeedbackErrorResponse(FeedbackErrorResponse value) =>
        new(Optional<FeedbackErrorResponse>.Some(value), default);

    private static SubmitEndpointFeedbackError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetFeedbackErrorResponse(out FeedbackErrorResponse value) =>
        _feedbackErrorResponseValue.TryGetValue(out value);

    private static Task<SubmitEndpointFeedbackError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 404 or 409 or 500 => response.Json<FeedbackErrorResponse>().As(AsFeedbackErrorResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SubmitEndpointFeedbackError> Response { get; } = new(Create);
}
