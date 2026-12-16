using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutIntegrationRequest
{
    /// <summary>
    /// A name for the integration.
    /// </summary>
    [JsonPropertyName("integrationName")]
    public required string IntegrationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("resourceConfig")]
    public required ResourceConfig ResourceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of integration. Currently, the only supported type is OPENSEARCH.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("integrationType")]
    public string IntegrationType { get; private init; } = "OPENSEARCH";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
