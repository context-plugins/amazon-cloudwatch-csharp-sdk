using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record MetricTransformation
{
    /// <summary>
    /// The name of the CloudWatch metric.
    /// </summary>
    [JsonPropertyName("metricName")]
    public required string MetricName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A custom namespace to contain your metric in CloudWatch. Use namespaces to group together metrics that are similar. For more information, see Namespaces.
    /// </summary>
    [JsonPropertyName("metricNamespace")]
    public required string MetricNamespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value to publish to the CloudWatch metric when a filter pattern matches a log event.
    /// </summary>
    [JsonPropertyName("metricValue")]
    public required string MetricValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// (Optional) The value to emit when a filter pattern does not match a log event. This value can be null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultValue")]
    public double? DefaultValue { get; init; }

    /// <summary>
    /// The fields to use as dimensions for the metric. One metric filter can include as many as three dimensions. Metrics extracted from log events are charged as custom metrics. To prevent unexpected high charges, do not specify high-cardinality fields such as IPAddress or requestID as dimensions. Each different value found for a dimension is treated as a separate metric and accrues charges as a separate custom metric. CloudWatch Logs disables a metric filter if it generates 1000 different name/value pairs for your specified dimensions within a certain amount of time. This helps to prevent accidenta
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dimensions")]
    public IReadOnlyDictionary<string, string>? Dimensions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The unit to assign to the metric. If you omit this, the unit is set as None.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public UnitAmazonCloudWatchMetricFilterApi? Unit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricTransformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricName.ValueEquals(other.MetricName)
            && MetricNamespace.ValueEquals(other.MetricNamespace)
            && MetricValue.ValueEquals(other.MetricValue)
            && DefaultValue.ValueEquals(other.DefaultValue)
            && Dimensions.ValueEquals(other.Dimensions)
            && Unit.ValueEquals(other.Unit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricName);
        hash.AddValue(MetricNamespace);
        hash.AddValue(MetricValue);
        hash.AddValue(DefaultValue);
        hash.AddValue(Dimensions);
        hash.AddValue(Unit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
