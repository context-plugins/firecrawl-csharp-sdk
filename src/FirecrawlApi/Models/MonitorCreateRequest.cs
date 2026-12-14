using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Core.Validation.Attributes;
using FirecrawlApi.Models.AnyOf;

namespace FirecrawlApi.Models;

public record MonitorCreateRequest
{
    [JsonPropertyName("name")]
    [MaxLength(256)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Schedule for monitor checks. Provide either <c>cron</c> or <c>text</c>.
    /// </summary>
    [JsonPropertyName("schedule")]
    public required MonitorSchedule Schedule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Webhook destination for monitor page and check completion events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public MonitorWebhook? Webhook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notification")]
    public MonitorNotification? Notification { get; init; }

    [JsonPropertyName("targets")]
    [MinLength(1)]
    [MaxLength(50)]
    public required IReadOnlyList<MonitorTarget> Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionDays")]
    [Minimum(1)]
    [Maximum(365)]
    public int? RetentionDays { get; init; } = 30;

    /// <summary>
    /// Plain-language goal used to judge whether changed pages are meaningful. If provided and <c>judgeEnabled</c> is omitted, judging is enabled automatically. Required (non-empty) when any target is a <c>search</c> target, unless <c>judgeEnabled</c> is <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("goal")]
    [MaxLength(2000)]
    public string? Goal { get; init; }

    /// <summary>
    /// Whether to judge changed pages against <c>goal</c>. Requires a non-empty <c>goal</c> to run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("judgeEnabled")]
    public bool? JudgeEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MonitorCreateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Schedule.ValueEquals(other.Schedule)
            && Webhook.ValueEquals(other.Webhook)
            && Notification.ValueEquals(other.Notification)
            && Targets.ValueEquals(other.Targets)
            && RetentionDays.ValueEquals(other.RetentionDays)
            && Goal.ValueEquals(other.Goal)
            && JudgeEnabled.ValueEquals(other.JudgeEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Schedule);
        hash.AddValue(Webhook);
        hash.AddValue(Notification);
        hash.AddValue(Targets);
        hash.AddValue(RetentionDays);
        hash.AddValue(Goal);
        hash.AddValue(JudgeEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
