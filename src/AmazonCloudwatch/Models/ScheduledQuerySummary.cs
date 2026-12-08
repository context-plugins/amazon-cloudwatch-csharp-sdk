using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ScheduledQuerySummary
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
    /// The status of the most recent execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastExecutionStatus")]
    public LastExecutionStatusScheduledQuerySummary? LastExecutionStatus { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConfiguration")]
    public DestinationConfiguration? DestinationConfiguration { get; init; }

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
}
