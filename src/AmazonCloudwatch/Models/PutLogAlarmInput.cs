using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record PutLogAlarmInput
{
    /// <summary>
    /// The name for the alarm. This name must be unique within the Amazon Web Services account and Region.
    /// </summary>
    [JsonPropertyName("AlarmName")]
    public required string AlarmName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmDescription")]
    public string? AlarmDescription { get; init; }

    [JsonPropertyName("ScheduledQueryConfiguration")]
    public required ScheduledQueryConfiguration ScheduledQueryConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of log lines from the most recent scheduled query execution to include in alarm action notifications. Valid range is 0 through 50. The default is 0, which means no log lines are included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionLogLineCount")]
    public int? ActionLogLineCount { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role that CloudWatch assumes to retrieve log events for inclusion in alarm action notifications. Required when ActionLogLineCount is greater than 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionLogLineRoleArn")]
    public string? ActionLogLineRoleArn { get; init; }

    /// <summary>
    /// Indicates whether actions should be executed during any changes to the alarm state. The default is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsEnabled")]
    public bool? ActionsEnabled { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the OK state from any other state. Each action is specified as an Amazon Resource Name (ARN). Valid Values: Amazon SNS actions: arn:aws:sns:region:account-id:sns-topic-name Lambda actions: Invoke the latest version of a Lambda function: arn:aws:lambda:region:account-id:function:function-name Invoke a specific version of a Lambda function: arn:aws:lambda:region:account-id:function:function-name:version-number Invoke a function by using an alias Lambda function: arn:aws:lambda:region:account-id:function:function-name:alias-name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OKActions")]
    public IReadOnlyList<string>? OkActions { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the ALARM state from any other state. Each action is specified as an Amazon Resource Name (ARN). Valid Values: Amazon SNS actions: arn:aws:sns:region:account-id:sns-topic-name Lambda actions: Invoke the latest version of a Lambda function: arn:aws:lambda:region:account-id:function:function-name Invoke a specific version of a Lambda function: arn:aws:lambda:region:account-id:function:function-name:version-number Invoke a function by using an alias Lambda function: arn:aws:lambda:region:account-id:function:function-name:alias-name Systems Man
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmActions")]
    public IReadOnlyList<string>? AlarmActions { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the INSUFFICIENT_DATA state from any other state. Each action is specified as an Amazon Resource Name (ARN). Valid Values: Amazon SNS actions: arn:aws:sns:region:account-id:sns-topic-name Lambda actions: Invoke the latest version of a Lambda function: arn:aws:lambda:region:account-id:function:function-name Invoke a specific version of a Lambda function: arn:aws:lambda:region:account-id:function:function-name:version-number Invoke a function by using an alias Lambda function: arn:aws:lambda:region:account-id:function:function-name:alias-name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsufficientDataActions")]
    public IReadOnlyList<string>? InsufficientDataActions { get; init; }

    /// <summary>
    /// The number of most recent scheduled query results to evaluate against the threshold (the N in M-of-N evaluation). Valid range is 1 through 100.
    /// </summary>
    [JsonPropertyName("QueryResultsToEvaluate")]
    public required int QueryResultsToEvaluate { get; init; }

    /// <summary>
    /// The number of query results, out of the most recent QueryResultsToEvaluate results, that must breach the threshold to trigger the alarm to transition to ALARM (the M in M-of-N evaluation). Must be less than or equal to QueryResultsToEvaluate.
    /// </summary>
    [JsonPropertyName("QueryResultsToAlarm")]
    public required int QueryResultsToAlarm { get; init; }

    /// <summary>
    /// The value to compare with the aggregated query result.
    /// </summary>
    [JsonPropertyName("Threshold")]
    public required double Threshold { get; init; }

    /// <summary>
    /// The arithmetic operation to use when comparing the aggregated query result and the threshold. The aggregated query result is used as the first operand. Valid values are GreaterThanThreshold, GreaterThanOrEqualToThreshold, LessThanThreshold, and LessThanOrEqualToThreshold.
    /// </summary>
    [JsonPropertyName("ComparisonOperator")]
    public required ComparisonOperatorAmazonCloudWatchAmazonCloudwatchApiApi ComparisonOperator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sets how this alarm is to handle missing data points. Valid values are breaching, notBreaching, ignore, and missing. If this parameter is omitted, the default behavior of missing is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TreatMissingData")]
    public string? TreatMissingData { get; init; }

    /// <summary>
    /// A list of key-value pairs to associate with the alarm. You can use tags to categorize and manage your alarms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmUpConfiguration")]
    public WarmUpConfiguration? WarmUpConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionConfiguration")]
    public ActionConfiguration? ActionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutLogAlarmInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlarmName.ValueEquals(other.AlarmName)
            && AlarmDescription.ValueEquals(other.AlarmDescription)
            && ScheduledQueryConfiguration.ValueEquals(other.ScheduledQueryConfiguration)
            && ActionLogLineCount.ValueEquals(other.ActionLogLineCount)
            && ActionLogLineRoleArn.ValueEquals(other.ActionLogLineRoleArn)
            && ActionsEnabled.ValueEquals(other.ActionsEnabled)
            && OkActions.ValueEquals(other.OkActions)
            && AlarmActions.ValueEquals(other.AlarmActions)
            && InsufficientDataActions.ValueEquals(other.InsufficientDataActions)
            && QueryResultsToEvaluate.ValueEquals(other.QueryResultsToEvaluate)
            && QueryResultsToAlarm.ValueEquals(other.QueryResultsToAlarm)
            && Threshold.ValueEquals(other.Threshold)
            && ComparisonOperator.ValueEquals(other.ComparisonOperator)
            && TreatMissingData.ValueEquals(other.TreatMissingData)
            && Tags.ValueEquals(other.Tags)
            && WarmUpConfiguration.ValueEquals(other.WarmUpConfiguration)
            && ActionConfiguration.ValueEquals(other.ActionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlarmName);
        hash.AddValue(AlarmDescription);
        hash.AddValue(ScheduledQueryConfiguration);
        hash.AddValue(ActionLogLineCount);
        hash.AddValue(ActionLogLineRoleArn);
        hash.AddValue(ActionsEnabled);
        hash.AddValue(OkActions);
        hash.AddValue(AlarmActions);
        hash.AddValue(InsufficientDataActions);
        hash.AddValue(QueryResultsToEvaluate);
        hash.AddValue(QueryResultsToAlarm);
        hash.AddValue(Threshold);
        hash.AddValue(ComparisonOperator);
        hash.AddValue(TreatMissingData);
        hash.AddValue(Tags);
        hash.AddValue(WarmUpConfiguration);
        hash.AddValue(ActionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
