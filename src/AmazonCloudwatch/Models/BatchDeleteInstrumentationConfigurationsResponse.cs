using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record BatchDeleteInstrumentationConfigurationsResponse
{
    /// <summary>
    /// Number of configurations successfully deleted. When deleting by scope, this is the total count of deleted items. When deleting by ARN list, this equals the length of SuccessfulDeletions.
    /// </summary>
    [JsonPropertyName("DeletedCount")]
    public required int DeletedCount { get; init; }

    /// <summary>
    /// List of successfully deleted configurations. Deleting by scope populates SignalType and LocationHash per item. Deleting by ARN list populates ResourceArn per item.
    /// </summary>
    [JsonPropertyName("SuccessfulDeletions")]
    public required IReadOnlyList<BatchDeleteSuccessfulDeletion> SuccessfulDeletions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of configurations that failed to delete.
    /// </summary>
    [JsonPropertyName("Errors")]
    public required IReadOnlyList<BatchDeleteError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteInstrumentationConfigurationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeletedCount.ValueEquals(other.DeletedCount)
            && SuccessfulDeletions.ValueEquals(other.SuccessfulDeletions)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeletedCount);
        hash.AddValue(SuccessfulDeletions);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
