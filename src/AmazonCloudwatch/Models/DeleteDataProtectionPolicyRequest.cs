using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteDataProtectionPolicyRequest
{
    /// <summary>
    /// The name or ARN of the log group that you want to delete the data protection policy for.
    /// </summary>
    [JsonPropertyName("logGroupIdentifier")]
    public required string LogGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
