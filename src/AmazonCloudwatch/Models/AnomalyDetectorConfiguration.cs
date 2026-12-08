using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record AnomalyDetectorConfiguration
{
    /// <summary>
    /// An array of time ranges to exclude from use when the anomaly detection model is trained. Use this to make sure that events that could cause unusual values for the metric, such as deployments, aren't used when CloudWatch creates the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludedTimeRanges")]
    public IReadOnlyList<RangeModel>? ExcludedTimeRanges { get; init; }

    /// <summary>
    /// The time zone to use for the metric. This is useful to enable the model to automatically account for daylight savings time changes if the metric is sensitive to such time changes. To specify a time zone, use the name of the time zone as specified in the standard tz database. For more information, see tz database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricTimezone")]
    public string? MetricTimezone { get; init; }

    /// <summary>
    /// The speed at which the anomaly detection model adapts to sustained changes in the metric's baseline. Faster adaptation lets the model track shifting workloads sooner, but increases the chance that the model treats a real, lasting change as normal. Valid values: FAST - The model adapts quickly to sustained changes in the baseline. NORMAL - The model adapts at a moderate pace. This is the default value. SLOW - The model adapts slowly, reducing the risk of treating a real change as normal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdaptationSpeed")]
    public AdaptationSpeed? AdaptationSpeed { get; init; }

    /// <summary>
    /// The aggressiveness with which CloudWatch filters outliers from the metric data that the anomaly detection model uses. Stronger filtering excludes more extreme values, which can produce a tighter band of expected values but may also suppress legitimate spikes. Valid values: MINIMAL - Excludes only the most extreme outliers. MODERATE - Excludes a moderate range of outliers. This is the default value. STRICT - Excludes a wider range of outliers, which can suppress legitimate spikes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutlierFilteringStrength")]
    public OutlierFilteringStrength? OutlierFilteringStrength { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnomalyDetectorConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExcludedTimeRanges.ValueEquals(other.ExcludedTimeRanges)
            && MetricTimezone.ValueEquals(other.MetricTimezone)
            && AdaptationSpeed.ValueEquals(other.AdaptationSpeed)
            && OutlierFilteringStrength.ValueEquals(other.OutlierFilteringStrength)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExcludedTimeRanges);
        hash.AddValue(MetricTimezone);
        hash.AddValue(AdaptationSpeed);
        hash.AddValue(OutlierFilteringStrength);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
