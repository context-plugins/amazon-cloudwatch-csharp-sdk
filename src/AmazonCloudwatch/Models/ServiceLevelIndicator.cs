using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ServiceLevelIndicator
{
    [JsonPropertyName("SliMetric")]
    public required ServiceLevelIndicatorMetric SliMetric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value that the SLI metric is compared to.
    /// </summary>
    [JsonPropertyName("MetricThreshold")]
    public required double MetricThreshold { get; init; }

    /// <summary>
    /// The arithmetic operation used when comparing the specified metric to the threshold.
    /// </summary>
    [JsonPropertyName("ComparisonOperator")]
    public required ComparisonOperatorAmazonCloudWatchOperationsApi ComparisonOperator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
