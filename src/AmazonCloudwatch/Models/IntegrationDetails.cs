using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record IntegrationDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("openSearchIntegrationDetails")]
    public OpenSearchIntegrationDetails? OpenSearchIntegrationDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
