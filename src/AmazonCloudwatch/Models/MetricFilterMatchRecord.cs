using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record MetricFilterMatchRecord
{
    /// <summary>
    /// The event number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventNumber")]
    public int? EventNumber { get; init; }

    /// <summary>
    /// The raw event data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventMessage")]
    public string? EventMessage { get; init; }

    /// <summary>
    /// The values extracted from the event data by the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extractedValues")]
    public IReadOnlyDictionary<string, string>? ExtractedValues
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricFilterMatchRecord? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventNumber.ValueEquals(other.EventNumber)
            && EventMessage.ValueEquals(other.EventMessage)
            && ExtractedValues.ValueEquals(other.ExtractedValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventNumber);
        hash.AddValue(EventMessage);
        hash.AddValue(ExtractedValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
