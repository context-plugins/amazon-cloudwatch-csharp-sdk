using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetInsightRuleReportOutput
{
    /// <summary>
    /// An array of the strings used as the keys for this rule. The keys are the dimensions used to classify contributors. If the rule contains more than one key, then each unique combination of values for the keys is counted as a unique contributor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyLabels")]
    public IReadOnlyList<string>? KeyLabels { get; init; }

    /// <summary>
    /// Specifies whether this rule aggregates contributor data by COUNT or SUM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AggregationStatistic")]
    public string? AggregationStatistic { get; init; }

    /// <summary>
    /// The sum of the values from all individual contributors that match the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AggregateValue")]
    public double? AggregateValue { get; init; }

    /// <summary>
    /// An approximate count of the unique contributors found by this rule in this time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateUniqueCount")]
    public int? ApproximateUniqueCount { get; init; }

    /// <summary>
    /// An array of the unique contributors found by this rule in this time period. If the rule contains multiple keys, each combination of values for the keys counts as a unique contributor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Contributors")]
    public IReadOnlyList<InsightRuleContributor>? Contributors { get; init; }

    /// <summary>
    /// A time series of metric data points that matches the time period in the rule request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricDatapoints")]
    public IReadOnlyList<InsightRuleMetricDatapoint>? MetricDatapoints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetInsightRuleReportOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyLabels.ValueEquals(other.KeyLabels)
            && AggregationStatistic.ValueEquals(other.AggregationStatistic)
            && AggregateValue.ValueEquals(other.AggregateValue)
            && ApproximateUniqueCount.ValueEquals(other.ApproximateUniqueCount)
            && Contributors.ValueEquals(other.Contributors)
            && MetricDatapoints.ValueEquals(other.MetricDatapoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyLabels);
        hash.AddValue(AggregationStatistic);
        hash.AddValue(AggregateValue);
        hash.AddValue(ApproximateUniqueCount);
        hash.AddValue(Contributors);
        hash.AddValue(MetricDatapoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
