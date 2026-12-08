using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ServiceLevelIndicatorMetric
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
    /// If this SLO monitors a CloudWatch metric or the result of a CloudWatch metric math expression, this structure includes the information about that metric or expression.
    /// </summary>
    [JsonPropertyName("MetricDataQueries")]
    public required IReadOnlyList<ApplicationSignalsMetricDataQuery> MetricDataQueries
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

    public virtual bool Equals(ServiceLevelIndicatorMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyAttributes.ValueEquals(other.KeyAttributes)
            && OperationName.ValueEquals(other.OperationName)
            && MetricType.ValueEquals(other.MetricType)
            && MetricDataQueries.ValueEquals(other.MetricDataQueries)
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
        hash.AddValue(MetricDataQueries);
        hash.AddValue(DependencyConfig);
        hash.AddValue(MetricSource);
        hash.AddValue(CompositeSliConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
