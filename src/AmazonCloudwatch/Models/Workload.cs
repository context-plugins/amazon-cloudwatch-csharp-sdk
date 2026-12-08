using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record Workload
{
    /// <summary>
    /// The ID of the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkloadId")]
    public string? WorkloadId { get; init; }

    /// <summary>
    /// The name of the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComponentName")]
    public string? ComponentName { get; init; }

    /// <summary>
    /// The name of the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkloadName")]
    public string? WorkloadName { get; init; }

    /// <summary>
    /// The tier of the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tier")]
    public TierWorkload? Tier { get; init; }

    /// <summary>
    /// If logging is supported for the resource type, shows whether the component has configured logs to be monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkloadRemarks")]
    public string? WorkloadRemarks { get; init; }

    /// <summary>
    /// Indicates whether all of the component configurations required to monitor a workload were provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MissingWorkloadConfig")]
    public bool? MissingWorkloadConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
