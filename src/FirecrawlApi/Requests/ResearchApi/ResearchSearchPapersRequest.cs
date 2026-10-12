using System;
using System.ComponentModel.DataAnnotations;
using FirecrawlApi.Core.Validation.Attributes;

namespace FirecrawlApi.Requests.ResearchApi;

/// <summary>
/// The inputs of the ResearchSearchPapers operation.
/// </summary>
public sealed record ResearchSearchPapersRequest
{
    /// <summary>
    /// Natural-language paper search query.
    /// </summary>
    [MinLength(1)]
    public required string Query { get; init; }

    /// <summary>
    /// Maximum number of ranked papers to return.
    /// </summary>
    [Minimum(1)]
    [Maximum(500)]
    public int K { get; init; } = 40;

    /// <summary>
    /// Author substring filter. Repeat or pass a comma-separated value; all filters must match.
    /// </summary>
    public string? Authors { get; init; }

    /// <summary>
    /// Paper category filter. Repeat or pass a comma-separated value; all filters must match.
    /// </summary>
    public string? Categories { get; init; }

    /// <summary>
    /// Inclusive lower bound on created/updated date.
    /// </summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// Inclusive upper bound on created/updated date.
    /// </summary>
    public DateTimeOffset? To { get; init; }
}
