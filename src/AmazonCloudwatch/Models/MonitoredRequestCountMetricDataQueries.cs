using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record MonitoredRequestCountMetricDataQueries
{
    /// <summary>
    /// If you want to count "good requests" to determine the percentage of successful requests for this request-based SLO, specify the metric to use as "good requests" in this structure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoodCountMetric")]
    public IReadOnlyList<ApplicationSignalsMetricDataQuery>? GoodCountMetric { get; init; }

    /// <summary>
    /// If you want to count "bad requests" to determine the percentage of successful requests for this request-based SLO, specify the metric to use as "bad requests" in this structure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BadCountMetric")]
    public IReadOnlyList<ApplicationSignalsMetricDataQuery>? BadCountMetric { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MonitoredRequestCountMetricDataQueries? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GoodCountMetric.ValueEquals(other.GoodCountMetric)
            && BadCountMetric.ValueEquals(other.BadCountMetric)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GoodCountMetric);
        hash.AddValue(BadCountMetric);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
