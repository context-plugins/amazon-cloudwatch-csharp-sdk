using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ListLogGroupsRequest
{
    /// <summary>
    /// Use this parameter to limit the returned log groups to only those with names that match the pattern that you specify. This parameter is a regular expression that can match prefixes and substrings, and supports wildcard matching and matching multiple patterns, as in the following examples. Use ^ to match log group names by prefix. For a substring match, specify the string to match. All matches are case sensitive To match multiple patterns, separate them with a | as in the example ^/aws/lambda|discovery You can specify as many as five different regular expression patterns in this field, each of
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupNamePattern")]
    public string? LogGroupNamePattern { get; init; }

    /// <summary>
    /// Use this parameter to limit the results to only those log groups in the specified log group class. If you omit this parameter, log groups of all classes can be returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupClass")]
    public LogGroupClassListLogGroupsRequest? LogGroupClass { get; init; }

    /// <summary>
    /// If you are using a monitoring account, set this to true to have the operation return log groups in the accounts listed in accountIdentifiers. If this parameter is set to true and accountIdentifiers contains a null value, the operation returns all log groups in the monitoring account and all log groups in all source accounts that are linked to the monitoring account. The default for this parameter is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeLinkedAccounts")]
    public bool? IncludeLinkedAccounts { get; init; }

    /// <summary>
    /// When includeLinkedAccounts is set to true, use this parameter to specify the list of accounts to search. You can specify as many as 20 account IDs in the array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIdentifiers")]
    public IReadOnlyList<string>? AccountIdentifiers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of log groups to return. If you omit this parameter, the default is up to 50 log groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// An array of data source filters to filter log groups by their associated data sources. You can filter by data source name, type, or both. Multiple filters within the same dimension are combined with OR logic, while filters across different dimensions are combined with AND logic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSources")]
    public IReadOnlyList<DataSourceFilter>? DataSources { get; init; }

    /// <summary>
    /// An array of field index names to filter log groups that have specific field indexes. Only log groups containing all specified field indexes are returned. You can specify 1 to 20 field index names, each with 1 to 512 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldIndexNames")]
    public IReadOnlyList<string>? FieldIndexNames { get; init; }

    /// <summary>
    /// An array of tag filters to return only log groups that have specific tags. Multiple filters are combined with AND logic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupTags")]
    public IReadOnlyList<TagFilter>? LogGroupTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListLogGroupsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupNamePattern.ValueEquals(other.LogGroupNamePattern)
            && LogGroupClass.ValueEquals(other.LogGroupClass)
            && IncludeLinkedAccounts.ValueEquals(other.IncludeLinkedAccounts)
            && AccountIdentifiers.ValueEquals(other.AccountIdentifiers)
            && NextToken.ValueEquals(other.NextToken)
            && Limit.ValueEquals(other.Limit)
            && DataSources.ValueEquals(other.DataSources)
            && FieldIndexNames.ValueEquals(other.FieldIndexNames)
            && LogGroupTags.ValueEquals(other.LogGroupTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupNamePattern);
        hash.AddValue(LogGroupClass);
        hash.AddValue(IncludeLinkedAccounts);
        hash.AddValue(AccountIdentifiers);
        hash.AddValue(NextToken);
        hash.AddValue(Limit);
        hash.AddValue(DataSources);
        hash.AddValue(FieldIndexNames);
        hash.AddValue(LogGroupTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
