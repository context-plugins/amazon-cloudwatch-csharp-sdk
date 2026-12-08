using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record Grok
{
    /// <summary>
    /// The path to the field in the log event that you want to parse. If you omit this value, the whole log message is parsed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// The grok pattern to match against the log event. For a list of supported grok patterns, see Supported grok patterns.
    /// </summary>
    [JsonPropertyName("match")]
    public required string Match
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
