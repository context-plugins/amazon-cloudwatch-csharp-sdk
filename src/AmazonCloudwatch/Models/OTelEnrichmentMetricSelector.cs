using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record OTelEnrichmentMetricSelector
{
    /// <summary>
    /// The namespace of the metrics to select. Namespaces are matched exactly and are case-sensitive.
    /// </summary>
    [JsonPropertyName("Namespace")]
    public required string Namespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The names of the metrics to select within the namespace. Metric names are matched exactly and are case-sensitive. If this parameter is omitted, every metric in the namespace is selected. A maximum of 100 metric names is allowed for each selector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricNames")]
    public IReadOnlyList<string>? MetricNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OTelEnrichmentMetricSelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespace.ValueEquals(other.Namespace)
            && MetricNames.ValueEquals(other.MetricNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Namespace);
        hash.AddValue(MetricNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
