using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetDeliveryRequest
{
    /// <summary>
    /// The ID of the delivery that you want to retrieve.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
