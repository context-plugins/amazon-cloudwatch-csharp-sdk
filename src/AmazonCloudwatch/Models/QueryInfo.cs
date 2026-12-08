using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record QueryInfo
{
    /// <summary>
    /// The query language used for this query. For more information about the query languages that CloudWatch Logs supports, see Supported query languages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryLanguage")]
    public QueryLanguageQueryInfo? QueryLanguage { get; init; }

    /// <summary>
    /// The unique ID number of this query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryId")]
    public string? QueryId { get; init; }

    /// <summary>
    /// The query string used in this query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryString")]
    public string? QueryString { get; init; }

    /// <summary>
    /// The status of this query. Possible values are Cancelled, Complete, Failed, Running, Scheduled, and Unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusQueryInfo? Status { get; init; }

    /// <summary>
    /// The date and time that this query was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createTime")]
    public int? CreateTime { get; init; }

    /// <summary>
    /// The name of the log group scanned by this query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// The duration in milliseconds that the query took to execute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryDuration")]
    public int? QueryDuration { get; init; }

    /// <summary>
    /// The total number of bytes scanned by the query. This indicates the cost associated with the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bytesScanned")]
    public double? BytesScanned { get; init; }

    /// <summary>
    /// The ARN of the user who ran the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userIdentity")]
    public string? UserIdentity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
