using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AppmonitorsRequest
{
    /// <summary>
    /// A unique identifier for this batch of RUM event data.
    /// </summary>
    [JsonPropertyName("BatchId")]
    public required string BatchId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("AppMonitorDetails")]
    public required AppMonitorDetails AppMonitorDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("UserDetails")]
    public required UserDetails UserDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of structures that contain the telemetry event data.
    /// </summary>
    [JsonPropertyName("RumEvents")]
    public required IReadOnlyList<RumEvent> RumEvents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If the app monitor uses a resource-based policy that requires PutRumEvents requests to specify a certain alias, specify that alias here. This alias will be compared to the rum:alias context key in the resource-based policy. For more information, see Using resource-based policies with CloudWatch RUM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Alias")]
    public string? Alias { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppmonitorsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BatchId.ValueEquals(other.BatchId)
            && AppMonitorDetails.ValueEquals(other.AppMonitorDetails)
            && UserDetails.ValueEquals(other.UserDetails)
            && RumEvents.ValueEquals(other.RumEvents)
            && Alias.ValueEquals(other.Alias)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BatchId);
        hash.AddValue(AppMonitorDetails);
        hash.AddValue(UserDetails);
        hash.AddValue(RumEvents);
        hash.AddValue(Alias);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
