using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record MetricGraph
{
    /// <summary>
    /// An array of metric data queries that define the metrics to be retrieved and analyzed as part of the audit finding context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricDataQueries")]
    public IReadOnlyList<ApplicationSignalsMetricDataQuery>? MetricDataQueries { get; init; }

    /// <summary>
    /// The start time for the metric data included in this graph. When used in a raw HTTP Query API, it is formatted as epoch time in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// The end time for the metric data included in this graph. When used in a raw HTTP Query API, it is formatted as epoch time in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public string? EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricGraph? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricDataQueries.ValueEquals(other.MetricDataQueries)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricDataQueries);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
