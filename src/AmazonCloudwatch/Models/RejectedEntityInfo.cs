using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record RejectedEntityInfo
{
    /// <summary>
    /// The type of error that caused the rejection of the entity when calling PutLogEvents.
    /// </summary>
    [JsonPropertyName("errorType")]
    public required ErrorType ErrorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
