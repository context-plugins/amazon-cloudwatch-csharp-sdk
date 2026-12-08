using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record Datapoint
{
    /// <summary>
    /// The time stamp used for the data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The number of metric values that contributed to the aggregate value of this data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleCount")]
    public double? SampleCount { get; init; }

    /// <summary>
    /// The average of the metric values that correspond to the data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Average")]
    public double? Average { get; init; }

    /// <summary>
    /// The sum of the metric values for the data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sum")]
    public double? Sum { get; init; }

    /// <summary>
    /// The minimum metric value for the data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Minimum")]
    public double? Minimum { get; init; }

    /// <summary>
    /// The maximum metric value for the data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Maximum")]
    public double? Maximum { get; init; }

    /// <summary>
    /// The standard unit for the data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public UnitAmazonCloudWatchAmazonCloudwatchApiApi? Unit { get; init; }

    /// <summary>
    /// The percentile statistic for the data point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendedStatistics")]
    public IReadOnlyDictionary<string, double>? ExtendedStatistics
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Datapoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timestamp.ValueEquals(other.Timestamp)
            && SampleCount.ValueEquals(other.SampleCount)
            && Average.ValueEquals(other.Average)
            && Sum.ValueEquals(other.Sum)
            && Minimum.ValueEquals(other.Minimum)
            && Maximum.ValueEquals(other.Maximum)
            && Unit.ValueEquals(other.Unit)
            && ExtendedStatistics.ValueEquals(other.ExtendedStatistics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timestamp);
        hash.AddValue(SampleCount);
        hash.AddValue(Average);
        hash.AddValue(Sum);
        hash.AddValue(Minimum);
        hash.AddValue(Maximum);
        hash.AddValue(Unit);
        hash.AddValue(ExtendedStatistics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
