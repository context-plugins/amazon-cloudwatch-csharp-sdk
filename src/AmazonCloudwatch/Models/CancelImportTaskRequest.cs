using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CancelImportTaskRequest
{
    /// <summary>
    /// The ID of the import task to cancel.
    /// </summary>
    [JsonPropertyName("importId")]
    public required string ImportId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
