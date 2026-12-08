using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteLookupTableRequest
{
    /// <summary>
    /// The ARN of the lookup table to delete.
    /// </summary>
    [JsonPropertyName("lookupTableArn")]
    public required string LookupTableArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
