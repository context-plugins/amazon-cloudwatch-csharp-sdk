using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ServiceLevelIndicatorMetricConfig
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
    /// The name of the CloudWatch metric to use for the SLO, when using a custom metric rather than Application Signals standard metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    /// <summary>
    /// The statistic to use for comparison to the threshold. It can be any CloudWatch statistic or extended statistic. For more information about statistics, see CloudWatch statistics definitions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statistic")]
    public string? Statistic { get; init; }

    /// <summary>
    /// The number of seconds to use as the period for SLO evaluation. Your application's performance is compared to the SLI during each period. For each period, the application is determined to have either achieved or not achieved the necessary performance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeriodSeconds")]
    public int? PeriodSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricSource")]
    public MetricSource? MetricSource { get; init; }

    /// <summary>
    /// If this SLO monitors a CloudWatch metric or the result of a CloudWatch metric math expression, use this structure to specify that metric or expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricDataQueries")]
    public IReadOnlyList<ApplicationSignalsMetricDataQuery>? MetricDataQueries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DependencyConfig")]
    public DependencyConfig? DependencyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompositeSliConfig")]
    public CompositeSliConfig? CompositeSliConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceLevelIndicatorMetricConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyAttributes.ValueEquals(other.KeyAttributes)
            && OperationName.ValueEquals(other.OperationName)
            && MetricType.ValueEquals(other.MetricType)
            && MetricName.ValueEquals(other.MetricName)
            && Statistic.ValueEquals(other.Statistic)
            && PeriodSeconds.ValueEquals(other.PeriodSeconds)
            && MetricSource.ValueEquals(other.MetricSource)
            && MetricDataQueries.ValueEquals(other.MetricDataQueries)
            && DependencyConfig.ValueEquals(other.DependencyConfig)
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
        hash.AddValue(MetricName);
        hash.AddValue(Statistic);
        hash.AddValue(PeriodSeconds);
        hash.AddValue(MetricSource);
        hash.AddValue(MetricDataQueries);
        hash.AddValue(DependencyConfig);
        hash.AddValue(CompositeSliConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
