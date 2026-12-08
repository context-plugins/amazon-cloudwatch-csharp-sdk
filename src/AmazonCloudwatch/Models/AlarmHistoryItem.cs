using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record AlarmHistoryItem
{
    /// <summary>
    /// The descriptive name for the alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmName")]
    public string? AlarmName { get; init; }

    /// <summary>
    /// The unique identifier of the alarm contributor associated with this history item, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmContributorId")]
    public string? AlarmContributorId { get; init; }

    /// <summary>
    /// The type of alarm, either metric alarm or composite alarm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmType")]
    public AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi? AlarmType { get; init; }

    /// <summary>
    /// The time stamp for the alarm history item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The type of alarm history item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HistoryItemType")]
    public HistoryItemType? HistoryItemType { get; init; }

    /// <summary>
    /// A summary of the alarm history, in text format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HistorySummary")]
    public string? HistorySummary { get; init; }

    /// <summary>
    /// Data about the alarm, in JSON format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HistoryData")]
    public string? HistoryData { get; init; }

    /// <summary>
    /// A map of attributes that describe the alarm contributor associated with this history item, providing context about the contributor's characteristics at the time of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmContributorAttributes")]
    public IReadOnlyDictionary<string, string>? AlarmContributorAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AlarmHistoryItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlarmName.ValueEquals(other.AlarmName)
            && AlarmContributorId.ValueEquals(other.AlarmContributorId)
            && AlarmType.ValueEquals(other.AlarmType)
            && Timestamp.ValueEquals(other.Timestamp)
            && HistoryItemType.ValueEquals(other.HistoryItemType)
            && HistorySummary.ValueEquals(other.HistorySummary)
            && HistoryData.ValueEquals(other.HistoryData)
            && AlarmContributorAttributes.ValueEquals(other.AlarmContributorAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlarmName);
        hash.AddValue(AlarmContributorId);
        hash.AddValue(AlarmType);
        hash.AddValue(Timestamp);
        hash.AddValue(HistoryItemType);
        hash.AddValue(HistorySummary);
        hash.AddValue(HistoryData);
        hash.AddValue(AlarmContributorAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
