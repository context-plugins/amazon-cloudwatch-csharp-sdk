using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteIntegrationRequest
{
    /// <summary>
    /// The name of the integration to delete. To find the name of your integration, use ListIntegrations.
    /// </summary>
    [JsonPropertyName("integrationName")]
    public required string IntegrationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify true to force the deletion of the integration even if vended logs dashboards currently exist. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("force")]
    public bool? Force { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
