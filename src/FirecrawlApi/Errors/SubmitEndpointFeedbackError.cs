using System;
using System.Diagnostics.CodeAnalysis;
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

    public bool TryGetFeedbackErrorResponse([NotNullWhen(true)] out FeedbackErrorResponse? value) =>
        _feedbackErrorResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FeedbackErrorResponse, TResult> onFeedbackErrorResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFeedbackErrorResponse(out var feedbackErrorResponseValue) => onFeedbackErrorResponse(
                feedbackErrorResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SubmitEndpointFeedbackError)} holds no value.")
        };

    public void Match(Action<FeedbackErrorResponse> onFeedbackErrorResponse, Action<RawError> otherwise)
    {
        if (TryGetFeedbackErrorResponse(out var feedbackErrorResponseValue)) onFeedbackErrorResponse(
            feedbackErrorResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SubmitEndpointFeedbackError)} holds no value.");
    }

    private static Task<SubmitEndpointFeedbackError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 404 or 409 or 500 => response.Json<FeedbackErrorResponse>().As(AsFeedbackErrorResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SubmitEndpointFeedbackError> Response { get; } = new(Create);
}
