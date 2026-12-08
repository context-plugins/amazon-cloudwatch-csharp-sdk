using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record MultiLocationConfig
{
    /// <summary>
    /// Indicates whether this canary is the Primary or a Replica in the multi-location configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationType")]
    public LocationType? LocationType { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the primary canary is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryLocation")]
    public string? PrimaryLocation { get; init; }

    /// <summary>
    /// A list of replicas for this canary. This field is present only for the primary location canary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Replicas")]
    public IReadOnlyList<Replica>? Replicas { get; init; }

    /// <summary>
    /// The overall replication state of the canary across all replica locations. This field is present only for the primary location canary. Valid values are InProgress, InSync, and Inconsistent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationState")]
    public ReplicationState? ReplicationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MultiLocationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationType.ValueEquals(other.LocationType)
            && PrimaryLocation.ValueEquals(other.PrimaryLocation)
            && Replicas.ValueEquals(other.Replicas)
            && ReplicationState.ValueEquals(other.ReplicationState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationType);
        hash.AddValue(PrimaryLocation);
        hash.AddValue(Replicas);
        hash.AddValue(ReplicationState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
