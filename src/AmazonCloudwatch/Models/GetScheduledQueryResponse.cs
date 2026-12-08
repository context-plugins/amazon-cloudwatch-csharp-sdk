using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record GetScheduledQueryResponse
{
    /// <summary>
    /// The ARN of the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledQueryArn")]
    public string? ScheduledQueryArn { get; init; }

    /// <summary>
    /// The name of the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The query language used by the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryLanguage")]
    public QueryLanguageGetScheduledQueryResponse? QueryLanguage { get; init; }

    /// <summary>
    /// The query string executed by the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryString")]
    public string? QueryString { get; init; }

    /// <summary>
    /// The log groups queried by the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupIdentifiers")]
    public IReadOnlyList<string>? LogGroupIdentifiers { get; init; }

    /// <summary>
    /// The cron expression that defines when the scheduled query runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleExpression")]
    public string? ScheduleExpression { get; init; }

    /// <summary>
    /// The timezone used for evaluating the schedule expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The time offset in seconds that defines the lookback period for the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimeOffset")]
    public int? StartTimeOffset { get; init; }

    /// <summary>
    /// The time offset in seconds that defines the end of the lookback period for the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTimeOffset")]
    public int? EndTimeOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConfiguration")]
    public DestinationConfiguration? DestinationConfiguration { get; init; }

    /// <summary>
    /// The current state of the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateVariantCuirjm? State { get; init; }

    /// <summary>
    /// The schedule type of the scheduled query. Valid values are CUSTOMER_MANAGED and AWS_MANAGED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleType")]
    public ScheduleType? ScheduleType { get; init; }

    /// <summary>
    /// The timestamp when the scheduled query was last executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTriggeredTime")]
    public int? LastTriggeredTime { get; init; }

    /// <summary>
    /// The status of the most recent execution of the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastExecutionStatus")]
    public LastExecutionStatus? LastExecutionStatus { get; init; }

    /// <summary>
    /// The start time for the scheduled query in Unix epoch format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleStartTime")]
    public int? ScheduleStartTime { get; init; }

    /// <summary>
    /// The end time for the scheduled query in Unix epoch format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleEndTime")]
    public int? ScheduleEndTime { get; init; }

    /// <summary>
    /// The ARN of the IAM role used to execute the query and deliver results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The timestamp when the scheduled query was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public int? CreationTime { get; init; }

    /// <summary>
    /// The timestamp when the scheduled query was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public int? LastUpdatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetScheduledQueryResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScheduledQueryArn.ValueEquals(other.ScheduledQueryArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && QueryLanguage.ValueEquals(other.QueryLanguage)
            && QueryString.ValueEquals(other.QueryString)
            && LogGroupIdentifiers.ValueEquals(other.LogGroupIdentifiers)
            && ScheduleExpression.ValueEquals(other.ScheduleExpression)
            && Timezone.ValueEquals(other.Timezone)
            && StartTimeOffset.ValueEquals(other.StartTimeOffset)
            && EndTimeOffset.ValueEquals(other.EndTimeOffset)
            && DestinationConfiguration.ValueEquals(other.DestinationConfiguration)
            && State.ValueEquals(other.State)
            && ScheduleType.ValueEquals(other.ScheduleType)
            && LastTriggeredTime.ValueEquals(other.LastTriggeredTime)
            && LastExecutionStatus.ValueEquals(other.LastExecutionStatus)
            && ScheduleStartTime.ValueEquals(other.ScheduleStartTime)
            && ScheduleEndTime.ValueEquals(other.ScheduleEndTime)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScheduledQueryArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(QueryLanguage);
        hash.AddValue(QueryString);
        hash.AddValue(LogGroupIdentifiers);
        hash.AddValue(ScheduleExpression);
        hash.AddValue(Timezone);
        hash.AddValue(StartTimeOffset);
        hash.AddValue(EndTimeOffset);
        hash.AddValue(DestinationConfiguration);
        hash.AddValue(State);
        hash.AddValue(ScheduleType);
        hash.AddValue(LastTriggeredTime);
        hash.AddValue(LastExecutionStatus);
        hash.AddValue(ScheduleStartTime);
        hash.AddValue(ScheduleEndTime);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
