using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record RequestBasedServiceLevelIndicatorConfig
{
    [JsonPropertyName("RequestBasedSliMetricConfig")]
    public required RequestBasedServiceLevelIndicatorMetricConfig RequestBasedSliMetricConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value that the SLI metric is compared to. This parameter is required if this SLO is tracking the Latency metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricThreshold")]
    public double? MetricThreshold { get; init; }

    /// <summary>
    /// The arithmetic operation to use when comparing the specified metric to the threshold. This parameter is required if this SLO is tracking the Latency metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComparisonOperator")]
    public ComparisonOperatorRequestBasedServiceLevelIndicatorConfig? ComparisonOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
