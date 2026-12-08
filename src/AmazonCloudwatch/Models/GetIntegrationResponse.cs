using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record GetIntegrationResponse
{
    /// <summary>
    /// The name of the integration.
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

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationDetails")]
    public IntegrationDetails? IntegrationDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
