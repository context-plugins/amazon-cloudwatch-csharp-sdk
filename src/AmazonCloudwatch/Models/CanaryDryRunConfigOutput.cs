using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CanaryDryRunConfigOutput
{
    /// <summary>
    /// The DryRunId associated with an existing canary’s dry run. You can use this DryRunId to retrieve information about the dry run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRunId")]
    public string? DryRunId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
