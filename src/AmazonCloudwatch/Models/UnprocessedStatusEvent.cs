using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record UnprocessedStatusEvent
{
    /// <summary>
    /// The type of instrumentation configuration for the unprocessed status event.
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationTypeUnprocessedStatusEvent InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The telemetry signal type for the unprocessed status event.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("SignalType")]
    public string SignalType { get; private init; } = "SNAPSHOT";

    /// <summary>
    /// The stable hash of the instrumentation location for the unprocessed event.
    /// </summary>
    [JsonPropertyName("LocationHash")]
    public required string LocationHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status that failed to be processed.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusUnprocessedStatusEvent Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of the status event that failed to be processed.
    /// </summary>
    [JsonPropertyName("Time")]
    public required string Time
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason why this status event could not be processed, such as throttling or validation errors.
    /// </summary>
    [JsonPropertyName("FailedReason")]
    public required FailedReason FailedReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
