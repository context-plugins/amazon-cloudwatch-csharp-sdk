using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutDeliveryDestinationPolicyRequest
{
    /// <summary>
    /// The name of the delivery destination to assign this policy to.
    /// </summary>
    [JsonPropertyName("deliveryDestinationName")]
    public required string DeliveryDestinationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The contents of the policy.
    /// </summary>
    [JsonPropertyName("deliveryDestinationPolicy")]
    public required string DeliveryDestinationPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
