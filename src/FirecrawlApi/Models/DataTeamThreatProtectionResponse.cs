using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record DataTeamThreatProtectionResponse
{
    /// <summary>
    /// Threat protection mode. <c>off</c> disables checks; <c>normal</c> checks URLs against Google Web Risk (+2 credits per URL scanned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public ModeOff? Mode { get; init; }

    /// <summary>
    /// Normalized score (0-100) at or above which a classifier verdict is blocked. Lower is stricter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("riskScoreThreshold")]
    [Minimum(0)]
    [Maximum(100)]
    public int? RiskScoreThreshold { get; init; }

    /// <summary>
    /// Exact domains or globs (e.g. <c>*.example.com</c>) always blocked, without a classifier call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blacklist")]
    public IReadOnlyList<string>? Blacklist { get; init; }

    /// <summary>
    /// Exact domains or globs always allowed. Wins over every other rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whitelist")]
    public IReadOnlyList<string>? Whitelist { get; init; }

    /// <summary>
    /// Top-level domains to block outright, lowercase without a leading dot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockedTlds")]
    public IReadOnlyList<string>? BlockedTlds { get; init; }

    /// <summary>
    /// Behavior when the classifier is unreachable: <c>closed</c> blocks (default), <c>open</c> allows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failurePolicy")]
    public FailurePolicyVariantJahuaq? FailurePolicy { get; init; }

    /// <summary>
    /// Whether individual requests may pass a <c>threatProtection</c> object. When false, such requests are rejected with 403.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowRequestOverrides")]
    public bool? AllowRequestOverrides { get; init; }

    /// <summary>
    /// Whether the organization has saved a policy (vs. serving defaults).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configured")]
    public bool? Configured { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataTeamThreatProtectionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mode.ValueEquals(other.Mode)
            && RiskScoreThreshold.ValueEquals(other.RiskScoreThreshold)
            && Blacklist.ValueEquals(other.Blacklist)
            && Whitelist.ValueEquals(other.Whitelist)
            && BlockedTlds.ValueEquals(other.BlockedTlds)
            && FailurePolicy.ValueEquals(other.FailurePolicy)
            && AllowRequestOverrides.ValueEquals(other.AllowRequestOverrides)
            && Configured.ValueEquals(other.Configured)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mode);
        hash.AddValue(RiskScoreThreshold);
        hash.AddValue(Blacklist);
        hash.AddValue(Whitelist);
        hash.AddValue(BlockedTlds);
        hash.AddValue(FailurePolicy);
        hash.AddValue(AllowRequestOverrides);
        hash.AddValue(Configured);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
