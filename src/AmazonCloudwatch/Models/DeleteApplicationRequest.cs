using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteApplicationRequest
{
    /// <summary>
    /// The name of the resource group.
    /// </summary>
    [JsonPropertyName("ResourceGroupName")]
    public required string ResourceGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
