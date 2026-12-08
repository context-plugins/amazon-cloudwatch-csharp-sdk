using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CanaryRunConfigOutput
{
    /// <summary>
    /// How long the canary is allowed to run before it must stop.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeoutInSeconds")]
    public int? TimeoutInSeconds { get; init; }

    /// <summary>
    /// The maximum amount of memory available to the canary while it is running, in MB. This value must be a multiple of 64.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryInMB")]
    public int? MemoryInMb { get; init; }

    /// <summary>
    /// Displays whether this canary run used active X-Ray tracing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveTracing")]
    public bool? ActiveTracing { get; init; }

    /// <summary>
    /// Specifies the amount of ephemeral storage (in MB) to allocate for the canary run during execution. This temporary storage is used for storing canary run artifacts (which are uploaded to an Amazon S3 bucket at the end of the run), and any canary browser operations. This temporary storage is cleared after the run is completed. Default storage value is 1024 MB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EphemeralStorage")]
    public int? EphemeralStorage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
