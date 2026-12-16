using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DeleteInstrumentationConfigurationRequest
{
    /// <summary>
    /// Type of instrumentation configuration (BREAKPOINT or PROBE). Required to identify the configuration to delete.
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationTypeDeleteInstrumentationConfigurationRequest InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Service name for the instrumentation configuration.
    /// </summary>
    [JsonPropertyName("Service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Environment name for the instrumentation configuration.
    /// </summary>
    [JsonPropertyName("Environment")]
    public required string Environment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Signal type for the instrumentation configuration.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("SignalType")]
    public string SignalType { get; private init; } = "SNAPSHOT";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("LocationIdentifier")]
    public required LocationIdentifier LocationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
