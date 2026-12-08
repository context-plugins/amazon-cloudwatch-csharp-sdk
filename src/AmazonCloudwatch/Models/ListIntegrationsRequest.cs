using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ListIntegrationsRequest
{
    /// <summary>
    /// To limit the results to integrations that start with a certain name prefix, specify that name prefix here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationNamePrefix")]
    public string? IntegrationNamePrefix { get; init; }

    /// <summary>
    /// To limit the results to integrations of a certain type, specify that type here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationType")]
    public IntegrationTypeListIntegrationsRequest? IntegrationType { get; init; }

    /// <summary>
    /// To limit the results to integrations with a certain status, specify that status here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationStatus")]
    public IntegrationStatusListIntegrationsRequest? IntegrationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
