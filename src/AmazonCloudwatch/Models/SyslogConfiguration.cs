using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record SyslogConfiguration
{
    /// <summary>
    /// The ARN of the log group associated with this syslog configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupArn")]
    public string? LogGroupArn { get; init; }

    /// <summary>
    /// The source type for the syslog configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceType")]
    public SourceType? SourceType { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint used for syslog ingestion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The time when the syslog configuration was created, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public int? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
