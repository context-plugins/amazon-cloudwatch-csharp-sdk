using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteIndexPolicyRequest
{
    /// <summary>
    /// The log group to delete the index policy for. You can specify either the name or the ARN of the log group.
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
