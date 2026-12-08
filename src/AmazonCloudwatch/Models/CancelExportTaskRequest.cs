using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CancelExportTaskRequest
{
    /// <summary>
    /// The ID of the export task.
    /// </summary>
    [JsonPropertyName("taskId")]
    public required string TaskId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
