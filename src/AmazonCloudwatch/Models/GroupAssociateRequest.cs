using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GroupAssociateRequest
{
    /// <summary>
    /// The ARN of the canary that you want to associate with the specified group.
    /// </summary>
    [JsonPropertyName("ResourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
