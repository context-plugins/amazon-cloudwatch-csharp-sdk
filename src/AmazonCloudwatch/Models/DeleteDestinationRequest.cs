using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteDestinationRequest
{
    /// <summary>
    /// The name of the destination.
    /// </summary>
    [JsonPropertyName("destinationName")]
    public required string DestinationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
