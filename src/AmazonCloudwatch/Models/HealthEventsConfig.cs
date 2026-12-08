using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record HealthEventsConfig
{
    /// <summary>
    /// The health event threshold percentage set for availability scores.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityScoreThreshold")]
    public double? AvailabilityScoreThreshold { get; init; }

    /// <summary>
    /// The health event threshold percentage set for performance scores.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceScoreThreshold")]
    public double? PerformanceScoreThreshold { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityLocalHealthEventsConfig")]
    public LocalHealthEventsConfig? AvailabilityLocalHealthEventsConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceLocalHealthEventsConfig")]
    public LocalHealthEventsConfig? PerformanceLocalHealthEventsConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
