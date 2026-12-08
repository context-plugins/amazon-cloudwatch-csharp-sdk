using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ScheduledQueryDestination
{
    /// <summary>
    /// The type of destination for query results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationType")]
    public DestinationType? DestinationType { get; init; }

    /// <summary>
    /// The identifier for the destination where results are delivered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationIdentifier")]
    public string? DestinationIdentifier { get; init; }

    /// <summary>
    /// The processing status of the destination delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusScheduledQueryDestination? Status { get; init; }

    /// <summary>
    /// The identifier of the processed result at the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processedIdentifier")]
    public string? ProcessedIdentifier { get; init; }

    /// <summary>
    /// Error message if destination processing failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
