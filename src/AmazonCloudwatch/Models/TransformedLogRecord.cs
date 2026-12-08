using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record TransformedLogRecord
{
    /// <summary>
    /// The event number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventNumber")]
    public int? EventNumber { get; init; }

    /// <summary>
    /// The original log event message before it was transformed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventMessage")]
    public string? EventMessage { get; init; }

    /// <summary>
    /// The log event message after being transformed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transformedEventMessage")]
    public string? TransformedEventMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
