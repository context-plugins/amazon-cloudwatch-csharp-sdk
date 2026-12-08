using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record LogGroupImpact
{
    /// <summary>
    /// The name of the log group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// The current effective retention period of the log group, in days. A value of NEVER_EXPIRE indicates that log events in the log group never expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentRetention")]
    public string? CurrentRetention { get; init; }

    /// <summary>
    /// The effective retention period of the log group, in days, after the change. A value of NEVER_EXPIRE indicates that log events in the log group would never expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proposedRetention")]
    public string? ProposedRetention { get; init; }

    /// <summary>
    /// The number of bytes stored in the log group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storedBytes")]
    public int? StoredBytes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
