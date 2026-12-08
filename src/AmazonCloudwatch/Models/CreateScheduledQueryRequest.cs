using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CreateScheduledQueryRequest
{
    /// <summary>
    /// The name of the scheduled query. The name must be unique within your account and region. Length must be between 1 and 300 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description for the scheduled query to help identify its purpose and functionality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The query language to use for the scheduled query. Valid values are CWLI, PPL, and SQL.
    /// </summary>
    [JsonPropertyName("queryLanguage")]
    public required QueryLanguageAmazonCloudWatchScheduledQueryApi QueryLanguage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The query string to execute. This is the same query syntax used in CloudWatch Logs Insights. Maximum length is 10,000 characters.
    /// </summary>
    [JsonPropertyName("queryString")]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of log group names or ARNs to query. You can specify between 1 and 50 log groups. Log groups can be identified by name or full ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupIdentifiers")]
    public IReadOnlyList<string>? LogGroupIdentifiers { get; init; }

    /// <summary>
    /// A cron expression that defines when the scheduled query runs. The expression uses standard cron syntax and supports minute-level precision. Maximum length is 256 characters.
    /// </summary>
    [JsonPropertyName("scheduleExpression")]
    public required string ScheduleExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timezone for evaluating the schedule expression. This determines when the scheduled query executes relative to the specified timezone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The time offset in seconds that defines the lookback period for the query. This determines how far back in time the query searches from the execution time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimeOffset")]
    public int? StartTimeOffset { get; init; }

    /// <summary>
    /// The time offset in seconds that defines the end of the lookback period for the query. Together with startTimeOffset, this determines the time window relative to the execution time over which the query runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTimeOffset")]
    public int? EndTimeOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConfiguration")]
    public DestinationConfiguration? DestinationConfiguration { get; init; }

    /// <summary>
    /// The start time for the scheduled query in Unix epoch format. The query will not execute before this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleStartTime")]
    public int? ScheduleStartTime { get; init; }

    /// <summary>
    /// The end time for the scheduled query in Unix epoch format. The query will stop executing after this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleEndTime")]
    public int? ScheduleEndTime { get; init; }

    /// <summary>
    /// The ARN of the IAM role that grants permissions to execute the query and deliver results to the specified destination. The role must have permissions to read from the specified log groups and write to the destination.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The initial state of the scheduled query. Valid values are ENABLED and DISABLED. Default is ENABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateAmazonCloudWatchScheduledQueryApi? State { get; init; }

    /// <summary>
    /// Key-value pairs to associate with the scheduled query for resource management and cost allocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateScheduledQueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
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
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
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
        hash.AddValue(ScheduleStartTime);
        hash.AddValue(ScheduleEndTime);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
