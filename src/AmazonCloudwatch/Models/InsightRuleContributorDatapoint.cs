using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record InsightRuleContributorDatapoint
{
    /// <summary>
    /// The timestamp of the data point.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The approximate value that this contributor added during this timestamp.
    /// </summary>
    [JsonPropertyName("ApproximateValue")]
    public required double ApproximateValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
