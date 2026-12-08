using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DescribeAlarmsOutput
{
    /// <summary>
    /// The information about any composite alarms returned by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompositeAlarms")]
    public IReadOnlyList<CompositeAlarm>? CompositeAlarms { get; init; }

    /// <summary>
    /// The information about any metric alarms returned by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricAlarms")]
    public IReadOnlyList<MetricAlarm>? MetricAlarms { get; init; }

    /// <summary>
    /// The information about any log alarms returned by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogAlarms")]
    public IReadOnlyList<LogAlarm>? LogAlarms { get; init; }

    /// <summary>
    /// The token that marks the start of the next batch of returned results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAlarmsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompositeAlarms.ValueEquals(other.CompositeAlarms)
            && MetricAlarms.ValueEquals(other.MetricAlarms)
            && LogAlarms.ValueEquals(other.LogAlarms)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompositeAlarms);
        hash.AddValue(MetricAlarms);
        hash.AddValue(LogAlarms);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
