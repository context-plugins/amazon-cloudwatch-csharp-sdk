using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record MetricAlarm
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

    /// <summary>
    /// The name of the metric associated with the alarm, if this is an alarm based on a single metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    /// <summary>
    /// The namespace of the metric associated with the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The statistic for the metric associated with the alarm, other than percentile. For percentile statistics, use ExtendedStatistic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statistic")]
    public StatisticMetricAlarm? Statistic { get; init; }

    /// <summary>
    /// The percentile statistic for the metric associated with the alarm. Specify a value between p0.0 and p100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendedStatistic")]
    public string? ExtendedStatistic { get; init; }

    /// <summary>
    /// The dimensions for the metric associated with the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<Dimension>? Dimensions { get; init; }

    /// <summary>
    /// The period, in seconds, over which the statistic is applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Period")]
    public int? Period { get; init; }

    /// <summary>
    /// The unit of the metric associated with the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public UnitMetricAlarm? Unit { get; init; }

    /// <summary>
    /// The number of periods over which data is compared to the specified threshold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationPeriods")]
    public int? EvaluationPeriods { get; init; }

    /// <summary>
    /// The number of data points that must be breaching to trigger the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatapointsToAlarm")]
    public int? DatapointsToAlarm { get; init; }

    /// <summary>
    /// The value to compare with the specified statistic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Threshold")]
    public double? Threshold { get; init; }

    /// <summary>
    /// The arithmetic operation to use when comparing the specified statistic and threshold. The specified statistic value is used as the first operand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComparisonOperator")]
    public ComparisonOperator? ComparisonOperator { get; init; }

    /// <summary>
    /// Sets how this alarm is to handle missing data points. The valid values are breaching, notBreaching, ignore, and missing. For more information, see Configuring how CloudWatch alarms treat missing data. If this parameter is omitted, the default behavior of missing is used. This parameter is not applicable to PromQL alarms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TreatMissingData")]
    public string? TreatMissingData { get; init; }

    /// <summary>
    /// Used only for alarms based on percentiles. If ignore, the alarm state does not change during periods with too few data points to be statistically significant. If evaluate or this parameter is not used, the alarm is always evaluated and possibly changes state no matter how many data points are available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluateLowSampleCountPercentile")]
    public string? EvaluateLowSampleCountPercentile { get; init; }

    /// <summary>
    /// An array of MetricDataQuery structures, used in an alarm based on a metric math expression. Each structure either retrieves a metric or performs a math expression. One item in the Metrics array is the math expression that the alarm watches. This expression by designated by having ReturnData set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metrics")]
    public IReadOnlyList<MetricDataQuery>? Metrics { get; init; }

    /// <summary>
    /// In an alarm based on an anomaly detection model, this is the ID of the ANOMALY_DETECTION_BAND function used as the threshold for the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThresholdMetricId")]
    public string? ThresholdMetricId { get; init; }

    /// <summary>
    /// If the value of this field is PARTIAL_DATA, it indicates that not all the available data was able to be retrieved due to quota limitations. For more information, see Create alarms on Metrics Insights queries. If the value of this field is EVALUATION_ERROR, it indicates configuration errors in alarm setup that require review and correction. Refer to StateReason field of the alarm for more details. If the value of this field is EVALUATION_FAILURE, it indicates temporary CloudWatch issues. We recommend manual monitoring until the issue is resolved
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationState")]
    public EvaluationState? EvaluationState { get; init; }

    /// <summary>
    /// The date and time that the alarm's StateValue most recently changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitionedTimestamp")]
    public DateTimeOffset? StateTransitionedTimestamp { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationWindow")]
    public EvaluationWindow? EvaluationWindow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmUpConfiguration")]
    public WarmUpConfiguration? WarmUpConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationCriteria")]
    public EvaluationCriteria? EvaluationCriteria { get; init; }

    /// <summary>
    /// The frequency, in seconds, at which the alarm is evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationInterval")]
    public int? EvaluationInterval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionConfiguration")]
    public ActionConfiguration? ActionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricAlarm? other)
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
            && MetricName.ValueEquals(other.MetricName)
            && Namespace.ValueEquals(other.Namespace)
            && Statistic.ValueEquals(other.Statistic)
            && ExtendedStatistic.ValueEquals(other.ExtendedStatistic)
            && Dimensions.ValueEquals(other.Dimensions)
            && Period.ValueEquals(other.Period)
            && Unit.ValueEquals(other.Unit)
            && EvaluationPeriods.ValueEquals(other.EvaluationPeriods)
            && DatapointsToAlarm.ValueEquals(other.DatapointsToAlarm)
            && Threshold.ValueEquals(other.Threshold)
            && ComparisonOperator.ValueEquals(other.ComparisonOperator)
            && TreatMissingData.ValueEquals(other.TreatMissingData)
            && EvaluateLowSampleCountPercentile.ValueEquals(other.EvaluateLowSampleCountPercentile)
            && Metrics.ValueEquals(other.Metrics)
            && ThresholdMetricId.ValueEquals(other.ThresholdMetricId)
            && EvaluationState.ValueEquals(other.EvaluationState)
            && StateTransitionedTimestamp.ValueEquals(other.StateTransitionedTimestamp)
            && EvaluationWindow.ValueEquals(other.EvaluationWindow)
            && WarmUpConfiguration.ValueEquals(other.WarmUpConfiguration)
            && EvaluationCriteria.ValueEquals(other.EvaluationCriteria)
            && EvaluationInterval.ValueEquals(other.EvaluationInterval)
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
        hash.AddValue(MetricName);
        hash.AddValue(Namespace);
        hash.AddValue(Statistic);
        hash.AddValue(ExtendedStatistic);
        hash.AddValue(Dimensions);
        hash.AddValue(Period);
        hash.AddValue(Unit);
        hash.AddValue(EvaluationPeriods);
        hash.AddValue(DatapointsToAlarm);
        hash.AddValue(Threshold);
        hash.AddValue(ComparisonOperator);
        hash.AddValue(TreatMissingData);
        hash.AddValue(EvaluateLowSampleCountPercentile);
        hash.AddValue(Metrics);
        hash.AddValue(ThresholdMetricId);
        hash.AddValue(EvaluationState);
        hash.AddValue(StateTransitionedTimestamp);
        hash.AddValue(EvaluationWindow);
        hash.AddValue(WarmUpConfiguration);
        hash.AddValue(EvaluationCriteria);
        hash.AddValue(EvaluationInterval);
        hash.AddValue(ActionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
