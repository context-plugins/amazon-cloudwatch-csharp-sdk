using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AlarmPromQlCriteria
{
    /// <summary>
    /// The PromQL query that the alarm evaluates. The query must return a result of vector type. Each entry in the vector result represents an alarm contributor.
    /// </summary>
    [JsonPropertyName("Query")]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The duration, in seconds, that a contributor must be continuously breaching before it transitions to the ALARM state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingPeriod")]
    public int? PendingPeriod { get; init; }

    /// <summary>
    /// The duration, in seconds, that a contributor must continuously not be breaching before it transitions back to the OK state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecoveryPeriod")]
    public int? RecoveryPeriod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
