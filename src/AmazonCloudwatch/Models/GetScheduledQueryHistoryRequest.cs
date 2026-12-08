using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record GetScheduledQueryHistoryRequest
{
    /// <summary>
    /// The ARN or name of the scheduled query to retrieve history for.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start time for the history query in Unix epoch format.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required int StartTime { get; init; }

    /// <summary>
    /// The end time for the history query in Unix epoch format.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required int EndTime { get; init; }

    /// <summary>
    /// An array of execution statuses to filter the history results. Only executions with the specified statuses are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStatuses")]
    public IReadOnlyList<ExecutionStatus>? ExecutionStatuses { get; init; }

    /// <summary>
    /// The maximum number of history records to return. Valid range is 1 to 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetScheduledQueryHistoryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && ExecutionStatuses.ValueEquals(other.ExecutionStatuses)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(ExecutionStatuses);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
