using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record MetricStreamStatisticsMetric
{
    /// <summary>
    /// The namespace of the metric.
    /// </summary>
    [JsonPropertyName("Namespace")]
    public required string Namespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the metric.
    /// </summary>
    [JsonPropertyName("MetricName")]
    public required string MetricName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
