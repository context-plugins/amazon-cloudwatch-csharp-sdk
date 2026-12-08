using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CaptureLimitsConfig
{
    /// <summary>
    /// The maximum number of times the instrumentation point can be hit before it is automatically disabled. Defaults to 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxHits")]
    public int? MaxHits { get; init; }

    /// <summary>
    /// The maximum length of captured string values in characters. Strings longer than this are truncated. Defaults to 128.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxStringLength")]
    public int? MaxStringLength { get; init; }

    /// <summary>
    /// The maximum number of items to capture from any collection to prevent large payloads. Defaults to 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCollectionWidth")]
    public int? MaxCollectionWidth { get; init; }

    /// <summary>
    /// The maximum nesting depth to traverse inside collections. Defaults to 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCollectionDepth")]
    public int? MaxCollectionDepth { get; init; }

    /// <summary>
    /// The maximum number of stack frames to capture in stack traces. Defaults to 2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxStackFrames")]
    public int? MaxStackFrames { get; init; }

    /// <summary>
    /// The maximum total size, in bytes, of a captured stack trace. Defaults to 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxStackTraceSize")]
    public int? MaxStackTraceSize { get; init; }

    /// <summary>
    /// The maximum depth for nested object traversal when capturing structured data. Defaults to 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxObjectDepth")]
    public int? MaxObjectDepth { get; init; }

    /// <summary>
    /// The maximum number of fields to capture for any object. Defaults to 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxFieldsPerObject")]
    public int? MaxFieldsPerObject { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
