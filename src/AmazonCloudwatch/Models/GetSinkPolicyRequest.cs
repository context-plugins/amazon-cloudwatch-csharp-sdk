using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetSinkPolicyRequest
{
    /// <summary>
    /// The ARN of the sink to retrieve the policy of.
    /// </summary>
    [JsonPropertyName("SinkIdentifier")]
    public required string SinkIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
