using System.ComponentModel.DataAnnotations;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Requests.ResearchApi;

/// <summary>
/// The inputs of the ResearchGetPaper operation.
/// </summary>
public sealed record ResearchGetPaperRequest
{
    /// <summary>
    /// Paper reference: a canonical paperId or source-specific primaryId.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// When present, returns the top matching full-text passages for this question. Omit it to inspect metadata only.
    /// </summary>
    [MinLength(1)]
    public string? Query { get; init; }

    /// <summary>
    /// Passage count for read mode. Only valid when query is present.
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int K { get; init; } = 4;
}
