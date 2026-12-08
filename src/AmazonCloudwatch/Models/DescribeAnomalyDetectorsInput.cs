using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DescribeAnomalyDetectorsInput
{
    /// <summary>
    /// Specifies the unique identifiers of the anomaly detectors to describe. You can specify up to 50 identifiers. If you specify this parameter, you cannot also specify the Namespace, MetricName, Dimensions, or AnomalyDetectorTypes metric filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnomalyDetectorIds")]
    public IReadOnlyList<string>? AnomalyDetectorIds { get; init; }

    /// <summary>
    /// Use the token returned by the previous operation to request the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in one operation. The maximum value that you can specify is 100. To retrieve the remaining results, make another call with the returned NextToken value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// Limits the results to only the anomaly detection models that are associated with the specified namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// Limits the results to only the anomaly detection models that are associated with the specified metric name. If there are multiple metrics with this name in different namespaces that have anomaly detection models, they're all returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    /// <summary>
    /// Limits the results to only the anomaly detection models that are associated with the specified metric dimensions. If there are multiple metrics that have these dimensions and have anomaly detection models associated, they're all returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<Dimension>? Dimensions { get; init; }

    /// <summary>
    /// The anomaly detector types to request when using DescribeAnomalyDetectorsInput. If empty, defaults to SINGLE_METRIC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnomalyDetectorTypes")]
    public IReadOnlyList<AnomalyDetectorType>? AnomalyDetectorTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAnomalyDetectorsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnomalyDetectorIds.ValueEquals(other.AnomalyDetectorIds)
            && NextToken.ValueEquals(other.NextToken)
            && MaxResults.ValueEquals(other.MaxResults)
            && Namespace.ValueEquals(other.Namespace)
            && MetricName.ValueEquals(other.MetricName)
            && Dimensions.ValueEquals(other.Dimensions)
            && AnomalyDetectorTypes.ValueEquals(other.AnomalyDetectorTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnomalyDetectorIds);
        hash.AddValue(NextToken);
        hash.AddValue(MaxResults);
        hash.AddValue(Namespace);
        hash.AddValue(MetricName);
        hash.AddValue(Dimensions);
        hash.AddValue(AnomalyDetectorTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
