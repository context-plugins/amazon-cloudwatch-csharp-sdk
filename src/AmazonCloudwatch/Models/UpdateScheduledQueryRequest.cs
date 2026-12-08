using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record UpdateScheduledQueryRequest
{
    /// <summary>
    /// The ARN or name of the scheduled query to update.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An updated description for the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The updated query language for the scheduled query.
    /// </summary>
    [JsonPropertyName("queryLanguage")]
    public required QueryLanguageUpdateScheduledQueryRequest QueryLanguage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated query string to execute.
    /// </summary>
    [JsonPropertyName("queryString")]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated array of log group names or ARNs to query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupIdentifiers")]
    public IReadOnlyList<string>? LogGroupIdentifiers { get; init; }

    /// <summary>
    /// The updated cron expression that defines when the scheduled query runs.
    /// </summary>
    [JsonPropertyName("scheduleExpression")]
    public required string ScheduleExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated timezone for evaluating the schedule expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The updated time offset in seconds that defines the lookback period for the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimeOffset")]
    public int? StartTimeOffset { get; init; }

    /// <summary>
    /// The updated time offset in seconds that defines the end of the lookback period for the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTimeOffset")]
    public int? EndTimeOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConfiguration")]
    public DestinationConfiguration? DestinationConfiguration { get; init; }

    /// <summary>
    /// The updated start time for the scheduled query in Unix epoch format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleStartTime")]
    public int? ScheduleStartTime { get; init; }

    /// <summary>
    /// The updated end time for the scheduled query in Unix epoch format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleEndTime")]
    public int? ScheduleEndTime { get; init; }

    /// <summary>
    /// The updated ARN of the IAM role that grants permissions to execute the query and deliver results.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated state of the scheduled query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateUpdateScheduledQueryRequest? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateScheduledQueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && Description.ValueEquals(other.Description)
            && QueryLanguage.ValueEquals(other.QueryLanguage)
            && QueryString.ValueEquals(other.QueryString)
            && LogGroupIdentifiers.ValueEquals(other.LogGroupIdentifiers)
            && ScheduleExpression.ValueEquals(other.ScheduleExpression)
            && Timezone.ValueEquals(other.Timezone)
            && StartTimeOffset.ValueEquals(other.StartTimeOffset)
            && EndTimeOffset.ValueEquals(other.EndTimeOffset)
            && DestinationConfiguration.ValueEquals(other.DestinationConfiguration)
            && ScheduleStartTime.ValueEquals(other.ScheduleStartTime)
            && ScheduleEndTime.ValueEquals(other.ScheduleEndTime)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(Description);
        hash.AddValue(QueryLanguage);
        hash.AddValue(QueryString);
        hash.AddValue(LogGroupIdentifiers);
        hash.AddValue(ScheduleExpression);
        hash.AddValue(Timezone);
        hash.AddValue(StartTimeOffset);
        hash.AddValue(EndTimeOffset);
        hash.AddValue(DestinationConfiguration);
        hash.AddValue(ScheduleStartTime);
        hash.AddValue(ScheduleEndTime);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
