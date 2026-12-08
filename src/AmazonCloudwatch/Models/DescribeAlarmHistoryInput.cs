using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DescribeAlarmHistoryInput
{
    /// <summary>
    /// The name of the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmName")]
    public string? AlarmName { get; init; }

    /// <summary>
    /// The unique identifier of a specific alarm contributor to filter the alarm history results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmContributorId")]
    public string? AlarmContributorId { get; init; }

    /// <summary>
    /// Use this parameter to specify whether you want the operation to return metric alarms, composite alarms, or log alarms. If you omit this parameter, only metric alarms are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmTypes")]
    public IReadOnlyList<AlarmTypeDescribeAlarmHistoryInput>? AlarmTypes { get; init; }

    /// <summary>
    /// The type of alarm histories to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HistoryItemType")]
    public HistoryItemTypeDescribeAlarmHistoryInput? HistoryItemType { get; init; }

    /// <summary>
    /// The starting date to retrieve alarm history.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The ending date to retrieve alarm history.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The maximum number of alarm history records to retrieve.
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

    /// <summary>
    /// Specified whether to return the newest or oldest alarm history first. Specify TimestampDescending to have the newest event history returned first, and specify TimestampAscending to have the oldest history returned first.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanBy")]
    public ScanBy? ScanBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAlarmHistoryInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlarmName.ValueEquals(other.AlarmName)
            && AlarmContributorId.ValueEquals(other.AlarmContributorId)
            && AlarmTypes.ValueEquals(other.AlarmTypes)
            && HistoryItemType.ValueEquals(other.HistoryItemType)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && MaxRecords.ValueEquals(other.MaxRecords)
            && NextToken.ValueEquals(other.NextToken)
            && ScanBy.ValueEquals(other.ScanBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlarmName);
        hash.AddValue(AlarmContributorId);
        hash.AddValue(AlarmTypes);
        hash.AddValue(HistoryItemType);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(MaxRecords);
        hash.AddValue(NextToken);
        hash.AddValue(ScanBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
