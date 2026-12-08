using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CompositeAlarm
{
    /// <summary>
    /// Indicates whether actions should be executed during any changes to the alarm state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsEnabled")]
    public bool? ActionsEnabled { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the ALARM state from any other state. Each action is specified as an Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmActions")]
    public IReadOnlyList<string>? AlarmActions { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmArn")]
    public string? AlarmArn { get; init; }

    /// <summary>
    /// The time stamp of the last update to the alarm configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmConfigurationUpdatedTimestamp")]
    public DateTimeOffset? AlarmConfigurationUpdatedTimestamp { get; init; }

    /// <summary>
    /// The description of the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmDescription")]
    public string? AlarmDescription { get; init; }

    /// <summary>
    /// The name of the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmName")]
    public string? AlarmName { get; init; }

    /// <summary>
    /// The rule that this alarm uses to evaluate its alarm state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmRule")]
    public string? AlarmRule { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the INSUFFICIENT_DATA state from any other state. Each action is specified as an Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsufficientDataActions")]
    public IReadOnlyList<string>? InsufficientDataActions { get; init; }

    /// <summary>
    /// The actions to execute when this alarm transitions to the OK state from any other state. Each action is specified as an Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OKActions")]
    public IReadOnlyList<string>? OkActions { get; init; }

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
    /// Tracks the timestamp of any state update, even if StateValue doesn't change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateUpdatedTimestamp")]
    public DateTimeOffset? StateUpdatedTimestamp { get; init; }

    /// <summary>
    /// The state value for the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateValue")]
    public StateValue? StateValue { get; init; }

    /// <summary>
    /// The timestamp of the last change to the alarm's StateValue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitionedTimestamp")]
    public DateTimeOffset? StateTransitionedTimestamp { get; init; }

    /// <summary>
    /// When the value is ALARM, it means that the actions are suppressed because the suppressor alarm is in ALARM When the value is WaitPeriod, it means that the actions are suppressed because the composite alarm is waiting for the suppressor alarm to go into into the ALARM state. The maximum waiting time is as specified in ActionsSuppressorWaitPeriod. After this time, the composite alarm performs its actions. When the value is ExtensionPeriod, it means that the actions are suppressed because the composite alarm is waiting after the suppressor alarm went out of the ALARM state. The maximum waiting ti
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsSuppressedBy")]
    public ActionsSuppressedBy? ActionsSuppressedBy { get; init; }

    /// <summary>
    /// Captures the reason for action suppression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsSuppressedReason")]
    public string? ActionsSuppressedReason { get; init; }

    /// <summary>
    /// Actions will be suppressed if the suppressor alarm is in the ALARM state. ActionsSuppressor can be an AlarmName or an Amazon Resource Name (ARN) from an existing alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsSuppressor")]
    public string? ActionsSuppressor { get; init; }

    /// <summary>
    /// The maximum time in seconds that the composite alarm waits for the suppressor alarm to go into the ALARM state. After this time, the composite alarm performs its actions. WaitPeriod is required only when ActionsSuppressor is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsSuppressorWaitPeriod")]
    public int? ActionsSuppressorWaitPeriod { get; init; }

    /// <summary>
    /// The maximum time in seconds that the composite alarm waits after suppressor alarm goes out of the ALARM state. After this time, the composite alarm performs its actions. ExtensionPeriod is required only when ActionsSuppressor is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionsSuppressorExtensionPeriod")]
    public int? ActionsSuppressorExtensionPeriod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionConfiguration")]
    public ActionConfiguration? ActionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CompositeAlarm? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionsEnabled.ValueEquals(other.ActionsEnabled)
            && AlarmActions.ValueEquals(other.AlarmActions)
            && AlarmArn.ValueEquals(other.AlarmArn)
            && AlarmConfigurationUpdatedTimestamp.ValueEquals(other.AlarmConfigurationUpdatedTimestamp)
            && AlarmDescription.ValueEquals(other.AlarmDescription)
            && AlarmName.ValueEquals(other.AlarmName)
            && AlarmRule.ValueEquals(other.AlarmRule)
            && InsufficientDataActions.ValueEquals(other.InsufficientDataActions)
            && OkActions.ValueEquals(other.OkActions)
            && StateReason.ValueEquals(other.StateReason)
            && StateReasonData.ValueEquals(other.StateReasonData)
            && StateUpdatedTimestamp.ValueEquals(other.StateUpdatedTimestamp)
            && StateValue.ValueEquals(other.StateValue)
            && StateTransitionedTimestamp.ValueEquals(other.StateTransitionedTimestamp)
            && ActionsSuppressedBy.ValueEquals(other.ActionsSuppressedBy)
            && ActionsSuppressedReason.ValueEquals(other.ActionsSuppressedReason)
            && ActionsSuppressor.ValueEquals(other.ActionsSuppressor)
            && ActionsSuppressorWaitPeriod.ValueEquals(other.ActionsSuppressorWaitPeriod)
            && ActionsSuppressorExtensionPeriod.ValueEquals(other.ActionsSuppressorExtensionPeriod)
            && ActionConfiguration.ValueEquals(other.ActionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionsEnabled);
        hash.AddValue(AlarmActions);
        hash.AddValue(AlarmArn);
        hash.AddValue(AlarmConfigurationUpdatedTimestamp);
        hash.AddValue(AlarmDescription);
        hash.AddValue(AlarmName);
        hash.AddValue(AlarmRule);
        hash.AddValue(InsufficientDataActions);
        hash.AddValue(OkActions);
        hash.AddValue(StateReason);
        hash.AddValue(StateReasonData);
        hash.AddValue(StateUpdatedTimestamp);
        hash.AddValue(StateValue);
        hash.AddValue(StateTransitionedTimestamp);
        hash.AddValue(ActionsSuppressedBy);
        hash.AddValue(ActionsSuppressedReason);
        hash.AddValue(ActionsSuppressor);
        hash.AddValue(ActionsSuppressorWaitPeriod);
        hash.AddValue(ActionsSuppressorExtensionPeriod);
        hash.AddValue(ActionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
