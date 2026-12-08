using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetInsightRuleReportInput
{
    /// <summary>
    /// The name of the rule that you want to see data from.
    /// </summary>
    [JsonPropertyName("RuleName")]
    public required string RuleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start time of the data to use in the report. When used in a raw HTTP Query API, it is formatted as yyyy-MM-dd'T'HH:mm:ss. For example, 2019-07-01T23:59:59.
    /// </summary>
    [JsonPropertyName("StartTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The end time of the data to use in the report. When used in a raw HTTP Query API, it is formatted as yyyy-MM-dd'T'HH:mm:ss. For example, 2019-07-01T23:59:59.
    /// </summary>
    [JsonPropertyName("EndTime")]
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The period, in seconds, to use for the statistics in the InsightRuleMetricDatapoint results.
    /// </summary>
    [JsonPropertyName("Period")]
    public required int Period { get; init; }

    /// <summary>
    /// The maximum number of contributors to include in the report. The range is 1 to 100. If you omit this, the default of 10 is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxContributorCount")]
    public int? MaxContributorCount { get; init; }

    /// <summary>
    /// Specifies which metrics to use for aggregation of contributor values for the report. You can specify one or more of the following metrics: UniqueContributors -- the number of unique contributors for each data point. MaxContributorValue -- the value of the top contributor for each data point. The identity of the contributor might change for each data point in the graph. If this rule aggregates by COUNT, the top contributor for each data point is the contributor with the most occurrences in that period. If the rule aggregates by SUM, the top contributor is the contributor with the highest sum in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metrics")]
    public IReadOnlyList<string>? Metrics { get; init; }

    /// <summary>
    /// Determines what statistic to use to rank the contributors. Valid values are Sum and Maximum.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderBy")]
    public string? OrderBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetInsightRuleReportInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleName.ValueEquals(other.RuleName)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Period.ValueEquals(other.Period)
            && MaxContributorCount.ValueEquals(other.MaxContributorCount)
            && Metrics.ValueEquals(other.Metrics)
            && OrderBy.ValueEquals(other.OrderBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleName);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Period);
        hash.AddValue(MaxContributorCount);
        hash.AddValue(Metrics);
        hash.AddValue(OrderBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
