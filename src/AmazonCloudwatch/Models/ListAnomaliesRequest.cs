using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ListAnomaliesRequest
{
    /// <summary>
    /// Use this to optionally limit the results to only the anomalies found by a certain anomaly detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("anomalyDetectorArn")]
    public string? AnomalyDetectorArn { get; init; }

    /// <summary>
    /// You can specify this parameter if you want to the operation to return only anomalies that are currently either suppressed or unsuppressed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressionState")]
    public SuppressionState? SuppressionState { get; init; }

    /// <summary>
    /// The maximum number of items to return. If you don't specify a value, the default maximum value of 50 items is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
