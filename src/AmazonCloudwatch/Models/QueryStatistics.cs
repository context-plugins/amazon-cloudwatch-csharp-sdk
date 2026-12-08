using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record QueryStatistics
{
    /// <summary>
    /// The number of log events that matched the query string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsMatched")]
    public double? RecordsMatched { get; init; }

    /// <summary>
    /// The total number of log events scanned during the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsScanned")]
    public double? RecordsScanned { get; init; }

    /// <summary>
    /// An estimate of the number of log events that were skipped when processing this query, because the query contained an indexed field. Skipping these entries lowers query costs and improves the query performance time. For more information about field indexes, see PutIndexPolicy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedRecordsSkipped")]
    public double? EstimatedRecordsSkipped { get; init; }

    /// <summary>
    /// The total number of bytes in the log events scanned during the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bytesScanned")]
    public double? BytesScanned { get; init; }

    /// <summary>
    /// An estimate of the number of bytes in the log events that were skipped when processing this query, because the query contained an indexed field. Skipping these entries lowers query costs and improves the query performance time. For more information about field indexes, see PutIndexPolicy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedBytesSkipped")]
    public double? EstimatedBytesSkipped { get; init; }

    /// <summary>
    /// The number of log groups that were scanned by this query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupsScanned")]
    public double? LogGroupsScanned { get; init; }

    /// <summary>
    /// The number of rows in the final query result set. This value represents the total number of output rows across all pages. For queries that include post-aggregation filters (such as stats count(*) by field | filter count &gt; threshold), this value might be less than recordsMatched. It reflects only the rows that survived all operations in the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resultCount")]
    public double? ResultCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
