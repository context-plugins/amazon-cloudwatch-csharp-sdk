using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record InstrumentationConfigurationStatusReport
{
    /// <summary>
    /// The type of instrumentation configuration being reported.
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationTypeInstrumentationConfigurationStatusReport InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The telemetry signal type for this instrumentation configuration.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("SignalType")]
    public string SignalType { get; private init; } = "SNAPSHOT";

    /// <summary>
    /// The stable hash of the instrumentation location that identifies the configuration being reported.
    /// </summary>
    [JsonPropertyName("LocationHash")]
    public required string LocationHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the instrumentation configuration: READY, ERROR, ACTIVE, or DISABLED.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusInstrumentationConfigurationStatusReport Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the status event occurred.
    /// </summary>
    [JsonPropertyName("Time")]
    public required string Time
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error cause when the status is ERROR, such as the file or method not being found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCause")]
    public ErrorCauseInstrumentationConfigurationStatusReport? ErrorCause { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
