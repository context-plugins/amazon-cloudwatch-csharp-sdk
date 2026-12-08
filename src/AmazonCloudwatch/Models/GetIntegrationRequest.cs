using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetIntegrationRequest
{
    /// <summary>
    /// The name of the integration that you want to find information about. To find the name of your integration, use ListIntegrations
    /// </summary>
    [JsonPropertyName("integrationName")]
    public required string IntegrationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
