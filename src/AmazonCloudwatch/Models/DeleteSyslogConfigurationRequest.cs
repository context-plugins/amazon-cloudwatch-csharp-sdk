using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteSyslogConfigurationRequest
{
    /// <summary>
    /// The name or ARN of the log group to remove the syslog configuration from.
    /// </summary>
    [JsonPropertyName("logGroupIdentifier")]
    public required string LogGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the VPC endpoint associated with the syslog configuration to delete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
