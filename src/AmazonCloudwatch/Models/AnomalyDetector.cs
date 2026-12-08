using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record AnomalyDetector
{
    /// <summary>
    /// The unique identifier of the anomaly detector. The identifier does not restrict access to a specific anomaly detector in an IAM policy. Permissions for anomaly detector operations apply to all anomaly detectors in the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnomalyDetectorId")]
    public string? AnomalyDetectorId { get; init; }

    /// <summary>
    /// The namespace of the metric associated with the anomaly detection model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The name of the metric associated with the anomaly detection model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    /// <summary>
    /// The metric dimensions associated with the anomaly detection model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<Dimension>? Dimensions { get; init; }

    /// <summary>
    /// The statistic associated with the anomaly detection model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stat")]
    public string? Stat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public AnomalyDetectorConfiguration? Configuration { get; init; }

    /// <summary>
    /// The current status of the anomaly detector's training.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateValue")]
    public StateValueAmazonCloudWatchAnomalyDetectorApi? StateValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricCharacteristics")]
    public MetricCharacteristics? MetricCharacteristics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SingleMetricAnomalyDetector")]
    public SingleMetricAnomalyDetector? SingleMetricAnomalyDetector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricMathAnomalyDetector")]
    public MetricMathAnomalyDetector? MetricMathAnomalyDetector { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnomalyDetector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnomalyDetectorId.ValueEquals(other.AnomalyDetectorId)
            && Namespace.ValueEquals(other.Namespace)
            && MetricName.ValueEquals(other.MetricName)
            && Dimensions.ValueEquals(other.Dimensions)
            && Stat.ValueEquals(other.Stat)
            && Configuration.ValueEquals(other.Configuration)
            && StateValue.ValueEquals(other.StateValue)
            && MetricCharacteristics.ValueEquals(other.MetricCharacteristics)
            && SingleMetricAnomalyDetector.ValueEquals(other.SingleMetricAnomalyDetector)
            && MetricMathAnomalyDetector.ValueEquals(other.MetricMathAnomalyDetector)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnomalyDetectorId);
        hash.AddValue(Namespace);
        hash.AddValue(MetricName);
        hash.AddValue(Dimensions);
        hash.AddValue(Stat);
        hash.AddValue(Configuration);
        hash.AddValue(StateValue);
        hash.AddValue(MetricCharacteristics);
        hash.AddValue(SingleMetricAnomalyDetector);
        hash.AddValue(MetricMathAnomalyDetector);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
