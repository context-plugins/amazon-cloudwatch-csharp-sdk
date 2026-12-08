using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record RequestBasedServiceLevelIndicatorMetric
{
    /// <summary>
    /// This is a string-to-string map that contains information about the type of object that this SLO is related to. It can include the following fields. Type designates the type of object that this SLO is related to. ResourceType specifies the type of the resource. This field is used only when the value of the Type field is Resource or AWS::Resource. Name specifies the name of the object. This is used only if the value of the Type field is Service, RemoteService, or AWS::Service. Identifier identifies the resource objects of this resource. This is used only if the value of the Type field is Resourc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyAttributes")]
    public IReadOnlyDictionary<string, string>? KeyAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// If the SLO monitors a specific operation of the service, this field displays that operation name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationName")]
    public string? OperationName { get; init; }

    /// <summary>
    /// If the SLO monitors either the LATENCY or AVAILABILITY metric that Application Signals collects, this field displays which of those metrics is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricType")]
    public MetricType? MetricType { get; init; }

    /// <summary>
    /// This structure defines the metric that is used as the "total requests" number for a request-based SLO. The number observed for this metric is divided by the number of "good requests" or "bad requests" that is observed for the metric defined in MonitoredRequestCountMetric.
    /// </summary>
    [JsonPropertyName("TotalRequestCountMetric")]
    public required IReadOnlyList<ApplicationSignalsMetricDataQuery> TotalRequestCountMetric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("MonitoredRequestCountMetric")]
    public required MonitoredRequestCountMetricDataQueries MonitoredRequestCountMetric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DependencyConfig")]
    public DependencyConfig? DependencyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricSource")]
    public MetricSource? MetricSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompositeSliConfig")]
    public CompositeSliConfig? CompositeSliConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestBasedServiceLevelIndicatorMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyAttributes.ValueEquals(other.KeyAttributes)
            && OperationName.ValueEquals(other.OperationName)
            && MetricType.ValueEquals(other.MetricType)
            && TotalRequestCountMetric.ValueEquals(other.TotalRequestCountMetric)
            && MonitoredRequestCountMetric.ValueEquals(other.MonitoredRequestCountMetric)
            && DependencyConfig.ValueEquals(other.DependencyConfig)
            && MetricSource.ValueEquals(other.MetricSource)
            && CompositeSliConfig.ValueEquals(other.CompositeSliConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyAttributes);
        hash.AddValue(OperationName);
        hash.AddValue(MetricType);
        hash.AddValue(TotalRequestCountMetric);
        hash.AddValue(MonitoredRequestCountMetric);
        hash.AddValue(DependencyConfig);
        hash.AddValue(MetricSource);
        hash.AddValue(CompositeSliConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
