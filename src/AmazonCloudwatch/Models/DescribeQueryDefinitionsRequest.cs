using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DescribeQueryDefinitionsRequest
{
    /// <summary>
    /// The query language used for this query. For more information about the query languages that CloudWatch Logs supports, see Supported query languages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryLanguage")]
    public QueryLanguage? QueryLanguage { get; init; }

    /// <summary>
    /// Use this parameter to filter your results to only the query definitions that have names that start with the prefix you specify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryDefinitionNamePrefix")]
    public string? QueryDefinitionNamePrefix { get; init; }

    /// <summary>
    /// Limits the number of returned query definitions to the specified number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
