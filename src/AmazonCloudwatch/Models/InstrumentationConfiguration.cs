using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record InstrumentationConfiguration
{
    /// <summary>
    /// The type of instrumentation for this configuration.
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationTypeVariantFhrqtp InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The service that this instrumentation configuration targets.
    /// </summary>
    [JsonPropertyName("Service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment where the service is running.
    /// </summary>
    [JsonPropertyName("Environment")]
    public required string Environment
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
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Location")]
    public required Location Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The stable hash derived from the location that uniquely identifies this instrumentation point within the service and environment.
    /// </summary>
    [JsonPropertyName("LocationHash")]
    public required string LocationHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional short description of the instrumentation configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp when this configuration expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresAt")]
    public string? ExpiresAt { get; init; }

    /// <summary>
    /// Client-side filters that determine which instances apply this instrumentation.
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
    /// The timestamp when this instrumentation configuration was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN for the instrumentation configuration
    /// </summary>
    [JsonPropertyName("ARN")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstrumentationConfiguration? other)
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
