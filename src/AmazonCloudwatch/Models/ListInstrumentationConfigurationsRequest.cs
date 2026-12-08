using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ListInstrumentationConfigurationsRequest
{
    /// <summary>
    /// The name of the service to retrieve instrumentation configurations for.
    /// </summary>
    [JsonPropertyName("Service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment that the service is running in.
    /// </summary>
    [JsonPropertyName("Environment")]
    public required string Environment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of instrumentation configuration (BREAKPOINT or PROBE). Required to determine which backing store to query.
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationTypeListInstrumentationConfigurationsRequest InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp from the last successful sync. When provided, the response returns Changed as false if nothing is new since this time, or returns the latest configurations when changes exist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SyncedAt")]
    public string? SyncedAt { get; init; }

    /// <summary>
    /// The maximum number of configurations to return in one call. The default is 50 and the maximum is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// Use the token returned by a previous call to retrieve the next page of configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
