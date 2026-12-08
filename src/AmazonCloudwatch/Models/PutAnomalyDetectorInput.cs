using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutAnomalyDetectorInput
{
    /// <summary>
    /// The namespace of the metric to create the anomaly detection model for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The name of the metric to create the anomaly detection model for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    /// <summary>
    /// The metric dimensions to create the anomaly detection model for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<Dimension>? Dimensions { get; init; }

    /// <summary>
    /// The statistic to use for the metric and the anomaly detection model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stat")]
    public string? Stat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public AnomalyDetectorConfiguration? Configuration { get; init; }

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

    public virtual bool Equals(PutAnomalyDetectorInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespace.ValueEquals(other.Namespace)
            && MetricName.ValueEquals(other.MetricName)
            && Dimensions.ValueEquals(other.Dimensions)
            && Stat.ValueEquals(other.Stat)
            && Configuration.ValueEquals(other.Configuration)
            && MetricCharacteristics.ValueEquals(other.MetricCharacteristics)
            && SingleMetricAnomalyDetector.ValueEquals(other.SingleMetricAnomalyDetector)
            && MetricMathAnomalyDetector.ValueEquals(other.MetricMathAnomalyDetector)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Namespace);
        hash.AddValue(MetricName);
        hash.AddValue(Dimensions);
        hash.AddValue(Stat);
        hash.AddValue(Configuration);
        hash.AddValue(MetricCharacteristics);
        hash.AddValue(SingleMetricAnomalyDetector);
        hash.AddValue(MetricMathAnomalyDetector);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
