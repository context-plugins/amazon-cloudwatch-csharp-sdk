using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record RequestBasedServiceLevelIndicator
{
    [JsonPropertyName("RequestBasedSliMetric")]
    public required RequestBasedServiceLevelIndicatorMetric RequestBasedSliMetric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This value is the threshold that the observed metric values of the SLI metric are compared to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricThreshold")]
    public double? MetricThreshold { get; init; }

    /// <summary>
    /// The arithmetic operation used when comparing the specified metric to the threshold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComparisonOperator")]
    public ComparisonOperatorAmazonCloudWatchOperationsApi? ComparisonOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
