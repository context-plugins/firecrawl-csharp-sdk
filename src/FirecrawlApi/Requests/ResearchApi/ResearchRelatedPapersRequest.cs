using System.ComponentModel.DataAnnotations;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Requests.ResearchApi;

/// <summary>
/// The inputs of the ResearchRelatedPapers operation.
/// </summary>
public sealed record ResearchRelatedPapersRequest
{
    /// <summary>
    /// Primary seed paper reference.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Natural-language ranking/filtering intent used for semantic ranking.
    /// </summary>
    [MinLength(1)]
    public required string Intent { get; init; }

    /// <summary>
    /// Structural expansion mode.
    /// </summary>
    public ModeResearchRelatedPapers Mode { get; init; } = ModeResearchRelatedPapers.Similar;

    /// <summary>
    /// Maximum number of related papers to return.
    /// </summary>
    [Minimum(1)]
    [Maximum(500)]
    public int K { get; init; } = 40;

    /// <summary>
    /// Apply an additional rerank over fused candidates.
    /// </summary>
    public bool? Rerank { get; init; }

    /// <summary>
    /// Additional seed paper reference. Repeat this parameter for multiple anchors.
    /// </summary>
    public string? Anchor { get; init; }
}
