using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record UpdateComponentConfigurationRequest
{
    /// <summary>
    /// The name of the resource group.
    /// </summary>
    [JsonPropertyName("ResourceGroupName")]
    public required string ResourceGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the component.
    /// </summary>
    [JsonPropertyName("ComponentName")]
    public required string ComponentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the application component is monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitor")]
    public bool? Monitor { get; init; }

    /// <summary>
    /// The tier of the application component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tier")]
    public TierAmazonCloudWatchOperationsApi? Tier { get; init; }

    /// <summary>
    /// The configuration settings of the component. The value is the escaped JSON of the configuration. For more information about the JSON format, see Working with JSON. You can send a request to DescribeComponentConfigurationRecommendation to see the recommended configuration for a component. For the complete format of the component configuration file, see Component Configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComponentConfiguration")]
    public string? ComponentConfiguration { get; init; }

    /// <summary>
    /// Automatically configures the component by applying the recommended configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoConfigEnabled")]
    public bool? AutoConfigEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
