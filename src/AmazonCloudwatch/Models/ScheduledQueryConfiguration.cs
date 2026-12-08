using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ScheduledQueryConfiguration
{
    /// <summary>
    /// The CloudWatch Logs query to execute on each scheduled run. Length constraints: maximum of 10,000 characters.
    /// </summary>
    [JsonPropertyName("QueryString")]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The log groups to query. Each entry can be a log group name or ARN. Use the ARN form when querying log groups in a different account (for example, when running cross-account queries from a monitoring account). The list must contain between 1 and 50 entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroupIdentifiers")]
    public IReadOnlyList<string>? LogGroupIdentifiers { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the CloudWatch Logs scheduled query that the alarm uses. This field is populated in DescribeAlarms responses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryARN")]
    public string? QueryArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that CloudWatch assumes when executing the scheduled query against the configured log groups.
    /// </summary>
    [JsonPropertyName("ScheduledQueryRoleARN")]
    public required string ScheduledQueryRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ScheduleConfiguration")]
    public required ScheduleConfiguration ScheduleConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expression that defines how to aggregate query results into one or more scalar values for alarm evaluation. For example, count(*) or avg(latency) by host | sort desc. Length constraints: minimum 1 character, maximum 2048 characters.
    /// </summary>
    [JsonPropertyName("AggregationExpression")]
    public required string AggregationExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key-value pairs to associate with the underlying scheduled query resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScheduledQueryConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryString.ValueEquals(other.QueryString)
            && LogGroupIdentifiers.ValueEquals(other.LogGroupIdentifiers)
            && QueryArn.ValueEquals(other.QueryArn)
            && ScheduledQueryRoleArn.ValueEquals(other.ScheduledQueryRoleArn)
            && ScheduleConfiguration.ValueEquals(other.ScheduleConfiguration)
            && AggregationExpression.ValueEquals(other.AggregationExpression)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryString);
        hash.AddValue(LogGroupIdentifiers);
        hash.AddValue(QueryArn);
        hash.AddValue(ScheduledQueryRoleArn);
        hash.AddValue(ScheduleConfiguration);
        hash.AddValue(AggregationExpression);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
