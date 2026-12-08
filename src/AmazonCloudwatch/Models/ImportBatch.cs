using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ImportBatch
{
    /// <summary>
    /// The unique identifier of the import batch.
    /// </summary>
    [JsonPropertyName("batchId")]
    public required string BatchId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the import batch. Valid values are IN_PROGRESS, CANCELLED, COMPLETED and FAILED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonCloudWatchOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error message if the batch failed to import. Only present when status is FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
