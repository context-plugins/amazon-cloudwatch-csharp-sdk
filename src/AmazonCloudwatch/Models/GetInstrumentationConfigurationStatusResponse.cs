using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record GetInstrumentationConfigurationStatusResponse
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
    /// The telemetry signal type echoed from the request.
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
    /// The status that was queried. If not specified in the request, this is ACTIVE.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusGetInstrumentationConfigurationStatusResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of status events within the requested time window, sorted with the most recent first. Error events include an error cause.
    /// </summary>
    [JsonPropertyName("Events")]
    public required IReadOnlyList<InstrumentationStatusEvent> Events
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Pagination token to continue retrieving status events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetInstrumentationConfigurationStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && Environment.ValueEquals(other.Environment)
            && SignalType.ValueEquals(other.SignalType)
            && Location.ValueEquals(other.Location)
            && Status.ValueEquals(other.Status)
            && Events.ValueEquals(other.Events)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(Environment);
        hash.AddValue(SignalType);
        hash.AddValue(Location);
        hash.AddValue(Status);
        hash.AddValue(Events);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
