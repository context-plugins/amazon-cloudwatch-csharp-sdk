using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ResourceMetricSelection
{
    /// <summary>
    /// The names of the metrics to collect for the resource. Amazon CloudWatch collects only the metrics that you list here.
    /// </summary>
    [JsonPropertyName("IncludeMetrics")]
    public required IReadOnlyList<string> IncludeMetrics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceMetricSelection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncludeMetrics.ValueEquals(other.IncludeMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncludeMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
