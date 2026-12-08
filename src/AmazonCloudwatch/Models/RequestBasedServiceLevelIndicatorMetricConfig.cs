using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record RequestBasedServiceLevelIndicatorMetricConfig
{
    /// <summary>
    /// If this SLO is related to a metric collected by Application Signals, you must use this field to specify which service the SLO metric is related to. To do so, you must specify at least the Type, Name, and Environment attributes. This is a string-to-string map. It can include the following fields. Type designates the type of object this is. ResourceType specifies the type of the resource. This field is used only when the value of the Type field is Resource or AWS::Resource. Name specifies the name of the object. This is used only if the value of the Type field is Service, RemoteService, or AWS::
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyAttributes")]
    public IReadOnlyDictionary<string, string>? KeyAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// If the SLO is to monitor a specific operation of the service, use this field to specify the name of that operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationName")]
    public string? OperationName { get; init; }

    /// <summary>
    /// If the SLO is to monitor either the LATENCY or AVAILABILITY metric that Application Signals collects, use this field to specify which of those metrics is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricType")]
    public MetricTypeVariantApdjyh? MetricType { get; init; }

    /// <summary>
    /// Use this structure to define the metric that you want to use as the "total requests" number for a request-based SLO. This result will be divided by the "good request" or "bad request" value defined in MonitoredRequestCountMetric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalRequestCountMetric")]
    public IReadOnlyList<ApplicationSignalsMetricDataQuery>? TotalRequestCountMetric { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoredRequestCountMetric")]
    public MonitoredRequestCountMetricDataQueries? MonitoredRequestCountMetric { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DependencyConfig")]
    public DependencyConfig? DependencyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricSource")]
    public MetricSource? MetricSource { get; init; }

    /// <summary>
    /// The name of the metric for SLOs on resources other than Application Signals services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompositeSliConfig")]
    public CompositeSliConfig? CompositeSliConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestBasedServiceLevelIndicatorMetricConfig? other)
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
            && MetricName.ValueEquals(other.MetricName)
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
        hash.AddValue(MetricName);
        hash.AddValue(CompositeSliConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
