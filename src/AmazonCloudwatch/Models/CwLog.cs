using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CwLog
{
    /// <summary>
    /// Indicated whether the app monitor stores copies of the data that RUM collects in CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CwLogEnabled")]
    public bool? CwLogEnabled { get; init; }

    /// <summary>
    /// The name of the log group where the copies are stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CwLogGroup")]
    public string? CwLogGroup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
