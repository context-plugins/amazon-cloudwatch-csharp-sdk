using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetDeliveryDestinationPolicyRequest
{
    /// <summary>
    /// The name of the delivery destination that you want to retrieve the policy of.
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
