using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record RoundTripTime
{
    /// <summary>
    /// RTT at the 50th percentile (p50).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("P50")]
    public double? P50 { get; init; }

    /// <summary>
    /// RTT at the 90th percentile (p90).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("P90")]
    public double? P90 { get; init; }

    /// <summary>
    /// RTT at the 95th percentile (p95).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("P95")]
    public double? P95 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
