using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutMetricDataInput
{
    /// <summary>
    /// The namespace for the metric data. You can use ASCII characters for the namespace, except for control characters which are not supported. To avoid conflicts with Amazon Web Services service namespaces, you should not specify a namespace that begins with AWS/
    /// </summary>
    [JsonPropertyName("Namespace")]
    public required string Namespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data for the metrics. Use this parameter if your metrics do not contain associated entities. The array can include no more than 1000 metrics per call. The limit of metrics allowed, 1000, is the sum of both EntityMetricData and MetricData metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricData")]
    public IReadOnlyList<MetricDatum>? MetricData { get; init; }

    /// <summary>
    /// Data for metrics that contain associated entity information. You can include up to two EntityMetricData objects, each of which can contain a single Entity and associated metrics. The limit of metrics allowed, 1000, is the sum of both EntityMetricData and MetricData metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityMetricData")]
    public IReadOnlyList<EntityMetricData>? EntityMetricData { get; init; }

    /// <summary>
    /// Whether to accept valid metric data when an invalid entity is sent. When set to true: Any validation error (for entity or metric data) will fail the entire request, and no data will be ingested. The failed operation will return a 400 result with the error. When set to false: Validation errors in the entity will not associate the metric with the entity, but the metric data will still be accepted and ingested. Validation errors in the metric data will fail the entire request, and no data will be ingested. In the case of an invalid entity, the operation will return a 200 status, but an additional
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StrictEntityValidation")]
    public bool? StrictEntityValidation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutMetricDataInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespace.ValueEquals(other.Namespace)
            && MetricData.ValueEquals(other.MetricData)
            && EntityMetricData.ValueEquals(other.EntityMetricData)
            && StrictEntityValidation.ValueEquals(other.StrictEntityValidation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Namespace);
        hash.AddValue(MetricData);
        hash.AddValue(EntityMetricData);
        hash.AddValue(StrictEntityValidation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
