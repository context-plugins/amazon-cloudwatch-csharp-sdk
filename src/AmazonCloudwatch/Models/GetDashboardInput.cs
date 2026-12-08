using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetDashboardInput
{
    /// <summary>
    /// The name of the dashboard to be described.
    /// </summary>
    [JsonPropertyName("DashboardName")]
    public required string DashboardName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
