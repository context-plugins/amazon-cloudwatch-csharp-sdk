using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record BurnRateConfiguration
{
    /// <summary>
    /// The number of minutes to use as the look-back window.
    /// </summary>
    [JsonPropertyName("LookBackWindowMinutes")]
    public required int LookBackWindowMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
