using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ListSyslogConfigurationsRequest
{
    /// <summary>
    /// The name or ARN of the log group to filter syslog configurations for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupIdentifier")]
    public string? LogGroupIdentifier { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint to filter syslog configurations for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The token for the next set of items to return. You received this token from a previous call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of syslog configurations to return in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
