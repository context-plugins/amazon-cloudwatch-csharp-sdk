using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CreateInstrumentationConfigurationResponse
{
    /// <summary>
    /// The type of instrumentation that was created, echoed from the request.
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationTypeCreateInstrumentationConfigurationResponse InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The service name for the instrumentation configuration, echoed from the request.
    /// </summary>
    [JsonPropertyName("Service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment for the instrumentation configuration, echoed from the request.
    /// </summary>
    [JsonPropertyName("Environment")]
    public required string Environment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The telemetry signal type for the instrumentation configuration, echoed from the request.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("SignalType")]
    public string SignalType { get; private init; } = "SNAPSHOT";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Location")]
    public required Location Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A stable hash computed from the location that uniquely identifies this instrumentation point within the service, environment, and signal type.
    /// </summary>
    [JsonPropertyName("LocationHash")]
    public required string LocationHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional description that was stored with the instrumentation configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp after which this configuration is no longer served to clients. Present only for BREAKPOINT configurations; PROBE configurations do not expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresAt")]
    public string? ExpiresAt { get; init; }

    /// <summary>
    /// The attribute filters returned with the configuration so SDKs can perform client-side targeting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeFilters")]
    public IReadOnlyList<string>? AttributeFilters { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("CaptureConfiguration")]
    public required CaptureConfiguration CaptureConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The server-generated creation timestamp for this instrumentation configuration.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN for the created instrumentation configuration
    /// </summary>
    [JsonPropertyName("ARN")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateInstrumentationConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstrumentationType.ValueEquals(other.InstrumentationType)
            && Service.ValueEquals(other.Service)
            && Environment.ValueEquals(other.Environment)
            && SignalType.ValueEquals(other.SignalType)
            && Location.ValueEquals(other.Location)
            && LocationHash.ValueEquals(other.LocationHash)
            && Description.ValueEquals(other.Description)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && AttributeFilters.ValueEquals(other.AttributeFilters)
            && CaptureConfiguration.ValueEquals(other.CaptureConfiguration)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstrumentationType);
        hash.AddValue(Service);
        hash.AddValue(Environment);
        hash.AddValue(SignalType);
        hash.AddValue(Location);
        hash.AddValue(LocationHash);
        hash.AddValue(Description);
        hash.AddValue(ExpiresAt);
        hash.AddValue(AttributeFilters);
        hash.AddValue(CaptureConfiguration);
        hash.AddValue(CreatedAt);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
