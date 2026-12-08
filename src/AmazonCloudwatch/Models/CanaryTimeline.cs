using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CanaryTimeline
{
    /// <summary>
    /// The date and time the canary was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// The date and time the canary was most recently modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModified")]
    public DateTimeOffset? LastModified { get; init; }

    /// <summary>
    /// The date and time that the canary's most recent run started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastStarted")]
    public DateTimeOffset? LastStarted { get; init; }

    /// <summary>
    /// The date and time that the canary's most recent run ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastStopped")]
    public DateTimeOffset? LastStopped { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
