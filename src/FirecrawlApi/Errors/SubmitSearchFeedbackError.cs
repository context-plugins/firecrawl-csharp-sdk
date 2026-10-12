using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class SubmitSearchFeedbackError : ApiError
{
    private readonly Optional<FeedbackErrorResponse> _feedbackErrorResponseValue;

    private SubmitSearchFeedbackError(Optional<FeedbackErrorResponse> feedbackErrorResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _feedbackErrorResponseValue = feedbackErrorResponseValue;
    }

    private static SubmitSearchFeedbackError AsFeedbackErrorResponse(FeedbackErrorResponse value) =>
        new(Optional<FeedbackErrorResponse>.Some(value), default);

    private static SubmitSearchFeedbackError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetFeedbackErrorResponse(out FeedbackErrorResponse value) =>
        _feedbackErrorResponseValue.TryGetValue(out value);

    private static Task<SubmitSearchFeedbackError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 404 or 409 or 500 => response.Json<FeedbackErrorResponse>().As(AsFeedbackErrorResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SubmitSearchFeedbackError> Response { get; } = new(Create);
}
