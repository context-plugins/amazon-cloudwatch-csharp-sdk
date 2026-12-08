using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ListAggregateLogGroupSummariesRequest
{
    /// <summary>
    /// When includeLinkedAccounts is set to true, use this parameter to specify the list of accounts to search. You can specify as many as 20 account IDs in the array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIdentifiers")]
    public IReadOnlyList<string>? AccountIdentifiers { get; init; }

    /// <summary>
    /// If you are using a monitoring account, set this to true to have the operation return log groups in the accounts listed in accountIdentifiers. If this parameter is set to true and accountIdentifiers contains a null value, the operation returns all log groups in the monitoring account and all log groups in all source accounts that are linked to the monitoring account. The default for this parameter is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeLinkedAccounts")]
    public bool? IncludeLinkedAccounts { get; init; }

    /// <summary>
    /// Filters the results by log group class to include only log groups of the specified class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupClass")]
    public LogGroupClassAmazonCloudWatchOperationsApi? LogGroupClass { get; init; }

    /// <summary>
    /// Use this parameter to limit the returned log groups to only those with names that match the pattern that you specify. This parameter is a regular expression that can match prefixes and substrings, and supports wildcard matching and matching multiple patterns, as in the following examples. Use ^ to match log group names by prefix. For a substring match, specify the string to match. All matches are case sensitive To match multiple patterns, separate them with a | as in the example ^/aws/lambda|discovery You can specify as many as five different regular expression patterns in this field, each of
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupNamePattern")]
    public string? LogGroupNamePattern { get; init; }

    /// <summary>
    /// Filters the results by data source characteristics to include only log groups associated with the specified data sources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSources")]
    public IReadOnlyList<DataSourceFilter>? DataSources { get; init; }

    /// <summary>
    /// Specifies how to group the log groups in the summary.
    /// </summary>
    [JsonPropertyName("groupBy")]
    public required GroupBy GroupBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of aggregated summaries to return. If you omit this parameter, the default is up to 50 aggregated summaries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAggregateLogGroupSummariesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIdentifiers.ValueEquals(other.AccountIdentifiers)
            && IncludeLinkedAccounts.ValueEquals(other.IncludeLinkedAccounts)
            && LogGroupClass.ValueEquals(other.LogGroupClass)
            && LogGroupNamePattern.ValueEquals(other.LogGroupNamePattern)
            && DataSources.ValueEquals(other.DataSources)
            && GroupBy.ValueEquals(other.GroupBy)
            && NextToken.ValueEquals(other.NextToken)
            && Limit.ValueEquals(other.Limit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIdentifiers);
        hash.AddValue(IncludeLinkedAccounts);
        hash.AddValue(LogGroupClass);
        hash.AddValue(LogGroupNamePattern);
        hash.AddValue(DataSources);
        hash.AddValue(GroupBy);
        hash.AddValue(NextToken);
        hash.AddValue(Limit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
