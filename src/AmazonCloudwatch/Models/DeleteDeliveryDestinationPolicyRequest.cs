using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteDeliveryDestinationPolicyRequest
{
    /// <summary>
    /// The name of the delivery destination that you want to delete the policy for.
    /// </summary>
    [JsonPropertyName("deliveryDestinationName")]
    public required string DeliveryDestinationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
