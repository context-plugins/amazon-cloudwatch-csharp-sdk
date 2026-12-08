using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record RetryConfigInput
{
    /// <summary>
    /// The maximum number of retries. The value must be less than or equal to 2.
    /// </summary>
    [JsonPropertyName("MaxRetries")]
    public required int MaxRetries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
