using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record UpdateResourceMetricsConfigurationOutput
{
    [JsonPropertyName("ResourceMetricsConfiguration")]
    public required ResourceMetricsConfiguration ResourceMetricsConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
