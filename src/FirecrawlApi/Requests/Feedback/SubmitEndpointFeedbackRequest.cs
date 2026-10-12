using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Feedback;

/// <summary>
/// The inputs of the SubmitEndpointFeedback operation.
/// </summary>
public sealed record SubmitEndpointFeedbackRequest
{
    public required EndpointFeedbackRequest Body { get; init; }
}
