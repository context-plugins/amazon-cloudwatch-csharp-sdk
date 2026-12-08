using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record IntegrationSummary
{
    /// <summary>
    /// The name of this integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationName")]
    public string? IntegrationName { get; init; }

    /// <summary>
    /// The type of integration. Integrations with OpenSearch Service have the type OPENSEARCH.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationType")]
    public IntegrationType? IntegrationType { get; init; }

    /// <summary>
    /// The current status of this integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationStatus")]
    public IntegrationStatus? IntegrationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
