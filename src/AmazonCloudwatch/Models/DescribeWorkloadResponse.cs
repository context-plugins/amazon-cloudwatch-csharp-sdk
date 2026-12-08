using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DescribeWorkloadResponse
{
    /// <summary>
    /// The ID of the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkloadId")]
    public string? WorkloadId { get; init; }

    /// <summary>
    /// If logging is supported for the resource type, shows whether the component has configured logs to be monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkloadRemarks")]
    public string? WorkloadRemarks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkloadConfiguration")]
    public WorkloadConfiguration? WorkloadConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
