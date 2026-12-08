using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ServiceLevelObjectiveEntity
{
    /// <summary>
    /// The name of the service level objective.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SloName")]
    public string? SloName { get; init; }

    /// <summary>
    /// The ARN of the service level objective. The SLO must be provided with ARN for cross-account access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SloArn")]
    public string? SloArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
