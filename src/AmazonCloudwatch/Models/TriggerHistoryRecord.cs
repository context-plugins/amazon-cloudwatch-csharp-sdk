using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record TriggerHistoryRecord
{
    /// <summary>
    /// The unique identifier for this query execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryId")]
    public string? QueryId { get; init; }

    /// <summary>
    /// The execution status of the scheduled query run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStatus")]
    public ExecutionStatusTriggerHistoryRecord? ExecutionStatus { get; init; }

    /// <summary>
    /// The timestamp when the scheduled query execution was triggered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggeredTimestamp")]
    public int? TriggeredTimestamp { get; init; }

    /// <summary>
    /// Error message if the query execution failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Information about destination processing for this query execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinations")]
    public IReadOnlyList<ScheduledQueryDestination>? Destinations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TriggerHistoryRecord? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryId.ValueEquals(other.QueryId)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && TriggeredTimestamp.ValueEquals(other.TriggeredTimestamp)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && Destinations.ValueEquals(other.Destinations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryId);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(TriggeredTimestamp);
        hash.AddValue(ErrorMessage);
        hash.AddValue(Destinations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
