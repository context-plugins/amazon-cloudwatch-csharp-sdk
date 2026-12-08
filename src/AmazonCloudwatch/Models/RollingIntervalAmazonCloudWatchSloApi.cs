using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record RollingIntervalAmazonCloudWatchSloApi
{
    /// <summary>
    /// Specifies the rolling interval unit.
    /// </summary>
    [JsonPropertyName("DurationUnit")]
    public required DurationUnitRollingInterval DurationUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the duration of each rolling interval. For example, if Duration is 7 and DurationUnit is DAY, each rolling interval is seven days.
    /// </summary>
    [JsonPropertyName("Duration")]
    public required int Duration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
