using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record BatchDeleteSuccessfulDeletion
{
    /// <summary>
    /// ARN of the deleted configuration (populated only when deleting by ARN list).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// Signal type of the deleted configuration (populated only when deleting by scope).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignalType")]
    public string? SignalType { get; init; }

    /// <summary>
    /// Location hash of the deleted configuration (populated only when deleting by scope).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationHash")]
    public string? LocationHash { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
