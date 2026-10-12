using System;

namespace FirecrawlApi.Requests.Extraction;

/// <summary>
/// The inputs of the GetExtractStatus operation.
/// </summary>
public sealed record GetExtractStatusRequest
{
    /// <summary>
    /// The ID of the extract job
    /// </summary>
    public required Guid Id { get; init; }
}
