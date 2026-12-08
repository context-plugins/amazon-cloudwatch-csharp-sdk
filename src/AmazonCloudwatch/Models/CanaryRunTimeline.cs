using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CanaryRunTimeline
{
    /// <summary>
    /// The start time of the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Started")]
    public DateTimeOffset? Started { get; init; }

    /// <summary>
    /// The end time of the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Completed")]
    public DateTimeOffset? Completed { get; init; }

    /// <summary>
    /// The time at which the metrics will be generated for this run or retries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricTimestampForRunAndRetries")]
    public DateTimeOffset? MetricTimestampForRunAndRetries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
