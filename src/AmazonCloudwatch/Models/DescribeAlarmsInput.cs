using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DescribeAlarmsInput
{
    /// <summary>
    /// The names of the alarms to retrieve information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmNames")]
    public IReadOnlyList<string>? AlarmNames { get; init; }

    /// <summary>
    /// An alarm name prefix. If you specify this parameter, you receive information about all alarms that have names that start with this prefix. If this parameter is specified, you cannot specify AlarmNames.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmNamePrefix")]
    public string? AlarmNamePrefix { get; init; }

    /// <summary>
    /// Use this parameter to specify whether you want the operation to return metric alarms, composite alarms, or log alarms. If you omit this parameter, only metric alarms are returned, even if composite alarms or log alarms exist in the account. For example, if you omit this parameter or specify MetricAlarms, the operation returns only a list of metric alarms. It does not return any composite alarms or log alarms, even if they exist in the account. If you specify CompositeAlarms, the operation returns only a list of composite alarms, and does not return any metric alarms or log alarms. If you speci
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmTypes")]
    public IReadOnlyList<AlarmType>? AlarmTypes { get; init; }

    /// <summary>
    /// If you use this parameter and specify the name of a composite alarm, the operation returns information about the "children" alarms of the alarm you specify. These are the metric alarms and composite alarms referenced in the AlarmRule field of the composite alarm that you specify in ChildrenOfAlarmName. Information about the composite alarm that you name in ChildrenOfAlarmName is not returned. If you specify ChildrenOfAlarmName, you cannot specify any other parameters in the request except for MaxRecords and NextToken. If you do so, you receive a validation error. Only the Alarm Name, ARN, Stat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChildrenOfAlarmName")]
    public string? ChildrenOfAlarmName { get; init; }

    /// <summary>
    /// If you use this parameter and specify the name of a metric or composite alarm, the operation returns information about the "parent" alarms of the alarm you specify. These are the composite alarms that have AlarmRule parameters that reference the alarm named in ParentsOfAlarmName. Information about the alarm that you specify in ParentsOfAlarmName is not returned. If you specify ParentsOfAlarmName, you cannot specify any other parameters in the request except for MaxRecords and NextToken. If you do so, you receive a validation error. Only the Alarm Name and ARN are returned by this operation whe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentsOfAlarmName")]
    public string? ParentsOfAlarmName { get; init; }

    /// <summary>
    /// Specify this parameter to receive information only about alarms that are currently in the state that you specify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateValue")]
    public StateValueDescribeAlarmsInput? StateValue { get; init; }

    /// <summary>
    /// Use this parameter to filter the results of the operation to only those alarms that use a certain alarm action. For example, you could specify the ARN of an SNS topic to find all alarms that send notifications to that topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionPrefix")]
    public string? ActionPrefix { get; init; }

    /// <summary>
    /// The maximum number of alarm descriptions to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRecords")]
    public int? MaxRecords { get; init; }

    /// <summary>
    /// The token returned by a previous call to indicate that there is more data available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAlarmsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlarmNames.ValueEquals(other.AlarmNames)
            && AlarmNamePrefix.ValueEquals(other.AlarmNamePrefix)
            && AlarmTypes.ValueEquals(other.AlarmTypes)
            && ChildrenOfAlarmName.ValueEquals(other.ChildrenOfAlarmName)
            && ParentsOfAlarmName.ValueEquals(other.ParentsOfAlarmName)
            && StateValue.ValueEquals(other.StateValue)
            && ActionPrefix.ValueEquals(other.ActionPrefix)
            && MaxRecords.ValueEquals(other.MaxRecords)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlarmNames);
        hash.AddValue(AlarmNamePrefix);
        hash.AddValue(AlarmTypes);
        hash.AddValue(ChildrenOfAlarmName);
        hash.AddValue(ParentsOfAlarmName);
        hash.AddValue(StateValue);
        hash.AddValue(ActionPrefix);
        hash.AddValue(MaxRecords);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
