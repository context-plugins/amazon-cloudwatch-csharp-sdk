using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record StatisticSet
{
    /// <summary>
    /// The number of samples used for the statistic set.
    /// </summary>
    [JsonPropertyName("SampleCount")]
    public required double SampleCount { get; init; }

    /// <summary>
    /// The sum of values for the sample set.
    /// </summary>
    [JsonPropertyName("Sum")]
    public required double Sum { get; init; }

    /// <summary>
    /// The minimum value of the sample set.
    /// </summary>
    [JsonPropertyName("Minimum")]
    public required double Minimum { get; init; }

    /// <summary>
    /// The maximum value of the sample set.
    /// </summary>
    [JsonPropertyName("Maximum")]
    public required double Maximum { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
