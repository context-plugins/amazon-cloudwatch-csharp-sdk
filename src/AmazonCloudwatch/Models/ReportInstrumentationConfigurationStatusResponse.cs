using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ReportInstrumentationConfigurationStatusResponse
{
    /// <summary>
    /// The service name echoed from the request.
    /// </summary>
    [JsonPropertyName("Service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The environment echoed from the request.
    /// </summary>
    [JsonPropertyName("Environment")]
    public required string Environment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status events that failed to be processed. Each entry includes the configuration identifiers, status, timestamp, and a reason for the failure.
    /// </summary>
    [JsonPropertyName("UnprocessedStatusEvents")]
    public required IReadOnlyList<UnprocessedStatusEvent> UnprocessedStatusEvents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReportInstrumentationConfigurationStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && Environment.ValueEquals(other.Environment)
            && UnprocessedStatusEvents.ValueEquals(other.UnprocessedStatusEvents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(Environment);
        hash.AddValue(UnprocessedStatusEvents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
