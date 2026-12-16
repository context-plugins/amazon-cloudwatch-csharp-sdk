using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CreateInstrumentationConfigurationRequest
{
    /// <summary>
    /// Type of instrumentation: BREAKPOINT (temporary) or PROBE (permanent)
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationTypeCreateInstrumentationConfigurationRequest InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the service to instrument. This should match the service.name resource attribute reported by the application.
    /// </summary>
    [JsonPropertyName("Service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment that the service is running in, such as eks:cluster-prod/namespace or ec2:production.
    /// </summary>
    [JsonPropertyName("Environment")]
    public required string Environment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The telemetry signal type to emit for this instrumentation. The supported value is SNAPSHOT.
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
    /// An optional short description (up to 50 characters) that explains the purpose of this instrumentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// For BREAKPOINT: optional, defaults to 24 hours, must be between 5 min and 24 hours. For PROBE: not supported. PROBE configurations are permanent and persist until explicitly deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresAt")]
    public string? ExpiresAt { get; init; }

    /// <summary>
    /// Client-side filters that target specific instances. Each object in the array is AND-matched on its keys, and multiple objects are OR-matched to decide where to apply the instrumentation.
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
    /// An optional list of key-value pairs to associate with the instrumentation configuration. Tags can help you organize and categorize your resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateInstrumentationConfigurationRequest? other)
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
            && Description.ValueEquals(other.Description)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && AttributeFilters.ValueEquals(other.AttributeFilters)
            && CaptureConfiguration.ValueEquals(other.CaptureConfiguration)
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(Description);
        hash.AddValue(ExpiresAt);
        hash.AddValue(AttributeFilters);
        hash.AddValue(CaptureConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
