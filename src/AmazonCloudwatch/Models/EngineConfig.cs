using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record EngineConfig
{
    /// <summary>
    /// Each engine configuration contains the ARN of the Lambda function that is used as the canary's engine for a specific browser type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineArn")]
    public string? EngineArn { get; init; }

    /// <summary>
    /// The browser type associated with this engine configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrowserType")]
    public BrowserTypeEngineConfig? BrowserType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
