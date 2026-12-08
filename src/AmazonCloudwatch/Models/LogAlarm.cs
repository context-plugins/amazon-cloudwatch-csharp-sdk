using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record LogAlarm
{
    /// <summary>
    /// The name of the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmName")]
    public string? AlarmName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmArn")]
    public string? AlarmArn { get; init; }

    /// <summary>
    /// The description of the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmDescription")]
    public string? AlarmDescription { get; init; }

    /// <summary>
    /// The time stamp of the last update to the alarm configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmConfigurationUpdatedTimestamp")]
    public DateTimeOffset? AlarmConfigurationUpdatedTimestamp { get; init; }

    /// <summary>
    /// Indicates whether actions should be executed during any changes to the alarm state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsEnabled")]
    public bool? ActionsEnabled { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the OK state from any other state. Each action is specified as an Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OKActions")]
    public IReadOnlyList<string>? OkActions { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the ALARM state from any other state. Each action is specified as an Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmActions")]
    public IReadOnlyList<string>? AlarmActions { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the INSUFFICIENT_DATA state from any other state. Each action is specified as an Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsufficientDataActions")]
    public IReadOnlyList<string>? InsufficientDataActions { get; init; }

    /// <summary>
    /// The state value for the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateValue")]
    public StateValue? StateValue { get; init; }

    /// <summary>
    /// An explanation for the alarm state, in text format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// An explanation for the alarm state, in JSON format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReasonData")]
    public string? StateReasonData { get; init; }

    /// <summary>
    /// The time stamp of the last update to the value of either the StateValue or EvaluationState parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateUpdatedTimestamp")]
    public DateTimeOffset? StateUpdatedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledQueryConfiguration")]
    public ScheduledQueryConfiguration? ScheduledQueryConfiguration { get; init; }

    /// <summary>
    /// The number of most recent scheduled query results that the alarm evaluates against the threshold (the N in M-of-N evaluation).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryResultsToEvaluate")]
    public int? QueryResultsToEvaluate { get; init; }

    /// <summary>
    /// The number of query results, out of the most recent QueryResultsToEvaluate results, that must breach the threshold to trigger the alarm to transition to ALARM (the M in M-of-N evaluation).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryResultsToAlarm")]
    public int? QueryResultsToAlarm { get; init; }

    /// <summary>
    /// The value to compare with the aggregated query result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Threshold")]
    public double? Threshold { get; init; }

    /// <summary>
    /// The arithmetic operation to use when comparing the aggregated query result and the threshold. The aggregated query result is used as the first operand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComparisonOperator")]
    public ComparisonOperatorLogAlarm? ComparisonOperator { get; init; }

    /// <summary>
    /// How this alarm handles missing data points. Valid values are breaching, notBreaching, ignore, and missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TreatMissingData")]
    public string? TreatMissingData { get; init; }

    /// <summary>
    /// The date and time that the alarm's StateValue most recently changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitionedTimestamp")]
    public DateTimeOffset? StateTransitionedTimestamp { get; init; }

    /// <summary>
    /// If the value of this field is EVALUATION_ERROR, it indicates configuration errors in the alarm setup that require review and correction. Refer to the StateReason field of the alarm for more details. If the value of this field is EVALUATION_FAILURE, it indicates temporary CloudWatch issues. We recommend manual monitoring until the issue is resolved. If the value of this field is PARTIAL_DATA, it indicates that the query returned the maximum 500 contributor groups but more matched. The alarm evaluates the available contributors, but results might be incomplete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationState")]
    public EvaluationStateLogAlarm? EvaluationState { get; init; }

    /// <summary>
    /// The number of log lines from the most recent scheduled query execution that are included in alarm action notifications. Valid range is 0 through 50. A value of 0 means no log lines are included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionLogLineCount")]
    public int? ActionLogLineCount { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that CloudWatch assumes to retrieve log events for inclusion in alarm action notifications. Set when ActionLogLineCount is greater than 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionLogLineRoleArn")]
    public string? ActionLogLineRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmUpConfiguration")]
    public WarmUpConfiguration? WarmUpConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionConfiguration")]
    public ActionConfiguration? ActionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LogAlarm? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlarmName.ValueEquals(other.AlarmName)
            && AlarmArn.ValueEquals(other.AlarmArn)
            && AlarmDescription.ValueEquals(other.AlarmDescription)
            && AlarmConfigurationUpdatedTimestamp.ValueEquals(other.AlarmConfigurationUpdatedTimestamp)
            && ActionsEnabled.ValueEquals(other.ActionsEnabled)
            && OkActions.ValueEquals(other.OkActions)
            && AlarmActions.ValueEquals(other.AlarmActions)
            && InsufficientDataActions.ValueEquals(other.InsufficientDataActions)
            && StateValue.ValueEquals(other.StateValue)
            && StateReason.ValueEquals(other.StateReason)
            && StateReasonData.ValueEquals(other.StateReasonData)
            && StateUpdatedTimestamp.ValueEquals(other.StateUpdatedTimestamp)
            && ScheduledQueryConfiguration.ValueEquals(other.ScheduledQueryConfiguration)
            && QueryResultsToEvaluate.ValueEquals(other.QueryResultsToEvaluate)
            && QueryResultsToAlarm.ValueEquals(other.QueryResultsToAlarm)
            && Threshold.ValueEquals(other.Threshold)
            && ComparisonOperator.ValueEquals(other.ComparisonOperator)
            && TreatMissingData.ValueEquals(other.TreatMissingData)
            && StateTransitionedTimestamp.ValueEquals(other.StateTransitionedTimestamp)
            && EvaluationState.ValueEquals(other.EvaluationState)
            && ActionLogLineCount.ValueEquals(other.ActionLogLineCount)
            && ActionLogLineRoleArn.ValueEquals(other.ActionLogLineRoleArn)
            && WarmUpConfiguration.ValueEquals(other.WarmUpConfiguration)
            && ActionConfiguration.ValueEquals(other.ActionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlarmName);
        hash.AddValue(AlarmArn);
        hash.AddValue(AlarmDescription);
        hash.AddValue(AlarmConfigurationUpdatedTimestamp);
        hash.AddValue(ActionsEnabled);
        hash.AddValue(OkActions);
        hash.AddValue(AlarmActions);
        hash.AddValue(InsufficientDataActions);
        hash.AddValue(StateValue);
        hash.AddValue(StateReason);
        hash.AddValue(StateReasonData);
        hash.AddValue(StateUpdatedTimestamp);
        hash.AddValue(ScheduledQueryConfiguration);
        hash.AddValue(QueryResultsToEvaluate);
        hash.AddValue(QueryResultsToAlarm);
        hash.AddValue(Threshold);
        hash.AddValue(ComparisonOperator);
        hash.AddValue(TreatMissingData);
        hash.AddValue(StateTransitionedTimestamp);
        hash.AddValue(EvaluationState);
        hash.AddValue(ActionLogLineCount);
        hash.AddValue(ActionLogLineRoleArn);
        hash.AddValue(WarmUpConfiguration);
        hash.AddValue(ActionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
