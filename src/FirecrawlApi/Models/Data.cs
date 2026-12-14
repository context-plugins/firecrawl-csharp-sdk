using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Extensions;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record Data
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitorId")]
    public Guid? MonitorId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusQueued? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger")]
    public Trigger? Trigger { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledFor")]
    public DateTimeOffset? ScheduledFor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finishedAt")]
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>
    /// Upper-bound credits reserved for this check before Firecrawl knows how many pages changed and require judging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedCredits")]
    public int? EstimatedCredits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reservedCredits")]
    public int? ReservedCredits { get; init; }

    /// <summary>
    /// Final credits charged for this check after scrapes, crawls, and any changed-page judge calls complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actualCredits")]
    public int? ActualCredits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingStatus")]
    public string? BillingStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public MonitorSummary? Summary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResults")]
    public string? TargetResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationStatus")]
    public IReadOnlyDictionary<string, JsonElement>? NotificationStatus
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pages")]
    public IReadOnlyList<MonitorCheckPage>? Pages { get; init; }

    /// <summary>
    /// URL to fetch the next page of monitor check page results, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next")]
    public string? Next { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Data? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && MonitorId.ValueEquals(other.MonitorId)
            && Status.ValueEquals(other.Status)
            && Trigger.ValueEquals(other.Trigger)
            && ScheduledFor.ValueEquals(other.ScheduledFor)
            && StartedAt.ValueEquals(other.StartedAt)
            && FinishedAt.ValueEquals(other.FinishedAt)
            && EstimatedCredits.ValueEquals(other.EstimatedCredits)
            && ReservedCredits.ValueEquals(other.ReservedCredits)
            && ActualCredits.ValueEquals(other.ActualCredits)
            && BillingStatus.ValueEquals(other.BillingStatus)
            && Summary.ValueEquals(other.Summary)
            && TargetResults.ValueEquals(other.TargetResults)
            && NotificationStatus.ValueEquals(other.NotificationStatus)
            && Error.ValueEquals(other.Error)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Pages.ValueEquals(other.Pages)
            && Next.ValueEquals(other.Next)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(MonitorId);
        hash.AddValue(Status);
        hash.AddValue(Trigger);
        hash.AddValue(ScheduledFor);
        hash.AddValue(StartedAt);
        hash.AddValue(FinishedAt);
        hash.AddValue(EstimatedCredits);
        hash.AddValue(ReservedCredits);
        hash.AddValue(ActualCredits);
        hash.AddValue(BillingStatus);
        hash.AddValue(Summary);
        hash.AddValue(TargetResults);
        hash.AddValue(NotificationStatus);
        hash.AddValue(Error);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Pages);
        hash.AddValue(Next);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
