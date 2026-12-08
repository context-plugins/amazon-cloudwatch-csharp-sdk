using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ServiceState
{
    /// <summary>
    /// The attribute filters that were applied when retrieving this service state information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeFilters")]
    public IReadOnlyList<AttributeFilter>? AttributeFilters { get; init; }

    /// <summary>
    /// The key attributes that identify this service, including Type, Name, and Environment information.
    /// </summary>
    [JsonPropertyName("Service")]
    public required IReadOnlyDictionary<string, string> Service
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// An array containing the most recent change events for this service, such as deployments, with information about when they occurred and who initiated them.
    /// </summary>
    [JsonPropertyName("LatestChangeEvents")]
    public required IReadOnlyList<ChangeEvent> LatestChangeEvents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeFilters.ValueEquals(other.AttributeFilters)
            && Service.ValueEquals(other.Service)
            && LatestChangeEvents.ValueEquals(other.LatestChangeEvents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeFilters);
        hash.AddValue(Service);
        hash.AddValue(LatestChangeEvents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
