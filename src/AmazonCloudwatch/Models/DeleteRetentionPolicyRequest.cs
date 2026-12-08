using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteRetentionPolicyRequest
{
    /// <summary>
    /// The name of the log group.
    /// </summary>
    [JsonPropertyName("logGroupName")]
    public required string LogGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
