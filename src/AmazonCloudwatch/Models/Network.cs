using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record Network
{
    /// <summary>
    /// The name of the internet service provider (ISP) or network (ASN).
    /// </summary>
    [JsonPropertyName("ASName")]
    public required string AsName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Autonomous System Number (ASN) of the internet provider or network.
    /// </summary>
    [JsonPropertyName("ASNumber")]
    public required int AsNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
