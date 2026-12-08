using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record InstrumentationConfigurationsPage
{
    /// <summary>
    /// The service name associated with the returned configurations.
    /// </summary>
    [JsonPropertyName("Service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment associated with the returned configurations.
    /// </summary>
    [JsonPropertyName("Environment")]
    public required string Environment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether there are configuration changes since the provided SyncedAt timestamp.
    /// </summary>
    [JsonPropertyName("Changed")]
    public required bool Changed { get; init; }

    /// <summary>
    /// The current set of active instrumentation configurations for the service and environment. Items omit service and environment because they are provided in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestConfigurations")]
    public IReadOnlyList<InstrumentationConfigurationWithoutServiceEnv>? LatestConfigurations { get; init; }

    /// <summary>
    /// The server timestamp to supply on the next sync call.
    /// </summary>
    [JsonPropertyName("SyncedAt")]
    public required string SyncedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The suggested number of seconds to wait before the next sync request. This is at least 60 seconds to prevent excessive polling.
    /// </summary>
    [JsonPropertyName("SyncInterval")]
    public required int SyncInterval { get; init; }

    /// <summary>
    /// Pagination token to continue listing configurations when more results are available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstrumentationConfigurationsPage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && Environment.ValueEquals(other.Environment)
            && Changed.ValueEquals(other.Changed)
            && LatestConfigurations.ValueEquals(other.LatestConfigurations)
            && SyncedAt.ValueEquals(other.SyncedAt)
            && SyncInterval.ValueEquals(other.SyncInterval)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(Environment);
        hash.AddValue(Changed);
        hash.AddValue(LatestConfigurations);
        hash.AddValue(SyncedAt);
        hash.AddValue(SyncInterval);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
