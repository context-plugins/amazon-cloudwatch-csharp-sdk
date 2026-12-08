using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record HealthEvent
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the event.
    /// </summary>
    [JsonPropertyName("EventArn")]
    public required string EventArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The internally-generated identifier of a specific network traffic impairment health event.
    /// </summary>
    [JsonPropertyName("EventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When a health event started.
    /// </summary>
    [JsonPropertyName("StartedAt")]
    public required string StartedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when a health event ended. If the health event is still active, then the end time is not set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndedAt")]
    public string? EndedAt { get; init; }

    /// <summary>
    /// When the health event was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// When the health event was last updated.
    /// </summary>
    [JsonPropertyName("LastUpdatedAt")]
    public required string LastUpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locations impacted by the health event.
    /// </summary>
    [JsonPropertyName("ImpactedLocations")]
    public required IReadOnlyList<ImpactedLocation> ImpactedLocations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of a health event.
    /// </summary>
    [JsonPropertyName("Status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The impact on total traffic that a health event has, in increased latency or reduced availability. This is the percentage of how much latency has increased or availability has decreased during the event, compared to what is typical for traffic from this client location to the Amazon Web Services location using this client network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentOfTotalTrafficImpacted")]
    public double? PercentOfTotalTrafficImpacted { get; init; }

    /// <summary>
    /// The type of impairment for a health event.
    /// </summary>
    [JsonPropertyName("ImpactType")]
    public required string ImpactType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the threshold percentage for performance or availability that was configured when Amazon CloudWatch Internet Monitor created the health event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthScoreThreshold")]
    public double? HealthScoreThreshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HealthEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventArn.ValueEquals(other.EventArn)
            && EventId.ValueEquals(other.EventId)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && ImpactedLocations.ValueEquals(other.ImpactedLocations)
            && Status.ValueEquals(other.Status)
            && PercentOfTotalTrafficImpacted.ValueEquals(other.PercentOfTotalTrafficImpacted)
            && ImpactType.ValueEquals(other.ImpactType)
            && HealthScoreThreshold.ValueEquals(other.HealthScoreThreshold)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventArn);
        hash.AddValue(EventId);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(ImpactedLocations);
        hash.AddValue(Status);
        hash.AddValue(PercentOfTotalTrafficImpacted);
        hash.AddValue(ImpactType);
        hash.AddValue(HealthScoreThreshold);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
