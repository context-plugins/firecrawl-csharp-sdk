using System;
using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Search;

/// <summary>
/// The inputs of the SubmitSearchFeedback operation.
/// </summary>
public sealed record SubmitSearchFeedbackRequest
{
    /// <summary>
    /// Search job id returned by /search.
    /// </summary>
    public required Guid JobId { get; init; }

    public required SearchFeedbackRequest Body { get; init; }
}
