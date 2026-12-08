using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CanaryEntity
{
    /// <summary>
    /// The name of the CloudWatch Synthetics canary.
    /// </summary>
    [JsonPropertyName("CanaryName")]
    public required string CanaryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
