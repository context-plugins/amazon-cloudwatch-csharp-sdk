using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record Window
{
    /// <summary>
    /// The unit of time for the exclusion window duration. Valid values: MINUTE, HOUR, DAY, MONTH.
    /// </summary>
    [JsonPropertyName("DurationUnit")]
    public required DurationUnitWindow DurationUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of time units for the exclusion window length.
    /// </summary>
    [JsonPropertyName("Duration")]
    public required int Duration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
