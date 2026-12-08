using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ListEntityEventsOutput
{
    /// <summary>
    /// The start of the time period that the returned change events apply to. When used in a raw HTTP Query API, it is formatted as epoch time in seconds. For example: 1698778057
    /// </summary>
    [JsonPropertyName("StartTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end of the time period that the returned change events apply to. When used in a raw HTTP Query API, it is formatted as epoch time in seconds. For example: 1698778057
    /// </summary>
    [JsonPropertyName("EndTime")]
    public required string EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of structures, where each structure contains information about one change event that occurred for the specified entity during the requested time period.
    /// </summary>
    [JsonPropertyName("ChangeEvents")]
    public required IReadOnlyList<ChangeEvent> ChangeEvents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Include this value in your next use of this API to get the next set of change events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListEntityEventsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && ChangeEvents.ValueEquals(other.ChangeEvents)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(ChangeEvents);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
