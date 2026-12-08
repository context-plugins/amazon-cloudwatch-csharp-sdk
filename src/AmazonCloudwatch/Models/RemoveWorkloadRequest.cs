using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record RemoveWorkloadRequest
{
    /// <summary>
    /// The name of the resource group.
    /// </summary>
    [JsonPropertyName("ResourceGroupName")]
    public required string ResourceGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the component.
    /// </summary>
    [JsonPropertyName("ComponentName")]
    public required string ComponentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the workload.
    /// </summary>
    [JsonPropertyName("WorkloadId")]
    public required string WorkloadId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
